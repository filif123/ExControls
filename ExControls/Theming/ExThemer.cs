using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ExControls;

/// <summary>
/// Applies a theme to the controls of a form. Controls with <see cref="IThemeable" /> style themselves; for the others
/// (DataGridView, ToolStrip, Panel…) the application registers a handler through <see cref="Register{T}" /> - the handler of
/// the nearest registered base type is used. A control without a handler is not changed and its child controls are not visited.
/// </summary>
/// <remarks>
/// A Windows contrast theme (Settings → Accessibility → Contrast themes) wins over the application themes: while it is on,
/// <see cref="Apply(Control, ExTheme)" /> applies <see cref="ExTheme.CreateHighContrast" /> instead of the given theme. When
/// it is turned on or off, the themes applied to the controls are applied again (see <see cref="FollowHighContrast" /> and
/// <see cref="HighContrastChanged" />).
/// </remarks>
public static class ExThemer
{
    private static readonly Dictionary<Type, Action<Control, ExTheme>> Handlers = new();

    // temy pouzite na prvky (mimo temy z ApplyTheme inych prvkov) - po zapnuti alebo vypnuti vysokeho kontrastu sa pouziju znova
    private static readonly List<WeakReference<Control>> Roots = [];
    private static readonly ConditionalWeakTable<Control, ExTheme> RootThemes = new();
    private static readonly object RootsLock = new();

    [ThreadStatic]
    private static int _depth;

    private static bool _watching;
    private static bool _highContrast;
    private static bool _followHighContrast = true;

    /// <summary>
    /// Gets or sets whether a Windows contrast theme wins over the application themes: while it is on,
    /// <see cref="Apply(Control, ExTheme)" /> applies <see cref="ExTheme.CreateHighContrast" /> instead of the given theme and
    /// self-drawn controls take the system colors. Defaults to <see langword="true" />; <see langword="false" /> keeps the
    /// application themes in high contrast. Changing it while a contrast theme is on applies the themes again.
    /// </summary>
    public static bool FollowHighContrast
    {
        get => _followHighContrast;
        set
        {
            if (_followHighContrast == value)
                return;
            _followHighContrast = value;
            if (SystemHighContrast())
                Reapply();
        }
    }

    /// <summary>
    /// Gets whether a Windows contrast theme is on and the controls follow it (<see cref="FollowHighContrast" />).
    /// </summary>
    public static bool IsHighContrast => _followHighContrast && SystemHighContrast();

    /// <summary>
    /// Occurs when a Windows contrast theme is turned on or off, after the themes applied through
    /// <see cref="Apply(Control, ExTheme)" /> were applied again (when <see cref="FollowHighContrast" /> is on), so the
    /// application can restyle what it themes by itself. It is raised on the UI thread that applied the first theme.
    /// </summary>
    public static event EventHandler? HighContrastChanged;

    /// <summary>
    /// Zapnuty vysoky kontrast pre testy (<see langword="null" /> = podla Windows).
    /// </summary>
    internal static bool? HighContrastOverride { get; set; }

    /// <summary>
    /// Registers a theme handler for controls of type <typeparamref name="T" /> and derived types (unless they have their own).
    /// The handler of a container should call <see cref="Apply(IEnumerable, ExTheme)" /> on its child controls.
    /// </summary>
    /// <typeparam name="T">type of the controls</typeparam>
    /// <param name="apply">handler that applies the theme to a control</param>
    public static void Register<T>(Action<T, ExTheme> apply) where T : Control
    {
        ArgumentNullException.ThrowIfNull(apply);
        Handlers[typeof(T)] = (control, theme) => apply((T)control, theme);
    }

    /// <summary>
    /// Applies the theme to the controls of a collection (e.g. <see cref="Control.Controls" />).
    /// </summary>
    /// <param name="controls">collection of controls</param>
    /// <param name="theme">theme to apply</param>
    public static void Apply(IEnumerable controls, ExTheme theme)
    {
        ArgumentNullException.ThrowIfNull(controls);

        foreach (Control control in controls)
            Apply(control, theme);
    }

    /// <summary>
    /// Applies the theme to a control and its context menu. While a Windows contrast theme is on (<see cref="IsHighContrast" />)
    /// the control gets <see cref="ExTheme.CreateHighContrast" /> instead; the given theme comes back when it is turned off.
    /// </summary>
    /// <param name="control">control to style</param>
    /// <param name="theme">theme to apply</param>
    public static void Apply(Control control, ExTheme theme)
    {
        ArgumentNullException.ThrowIfNull(control);
        ArgumentNullException.ThrowIfNull(theme);

        // temu pre vysoky kontrast si nepamata - po jeho vypnuti by sa pouzila znova
        if (_depth == 0 && !theme.IsHighContrast)
            Remember(control, theme);

        var effective = !theme.IsHighContrast && IsHighContrast ? ExTheme.CreateHighContrast(theme) : theme;
        _depth++;
        try
        {
            if (control is IThemeable themeable)
                themeable.ApplyTheme(effective);
            else
                FindHandler(control.GetType())?.Invoke(control, effective);

            if (control.ContextMenuStrip is { } menu)
                FindHandler(menu.GetType())?.Invoke(menu, effective);
        }
        finally
        {
            _depth--;
        }
    }

    /// <summary>
    /// Pouzije obsluhu zaregistrovanu pre typ prvku alebo jeho najblizsi predok (nie <see cref="IThemeable" />).
    /// </summary>
    /// <returns><see langword="true" />, ak program obsluhu zaregistroval - inak si prvok styl nastavi kniznica sama</returns>
    internal static bool ApplyHandler(Control control, ExTheme theme)
    {
        var handler = FindHandler(control.GetType());
        handler?.Invoke(control, theme);
        return handler is not null;
    }

    /// <summary>
    /// Keeps the properties of an object (a control, its part or a cell style) as they were before the first theme and
    /// restores them for the system style - a control switched from the custom style back to the system one then looks
    /// like a control that never had the custom style. Call it in a handler (or <see cref="IThemeable.ApplyTheme" />) before
    /// the properties change; they are restored in the given order. A property that was not set (inherited from the parent
    /// or default) is reset, so it inherits again.
    /// </summary>
    /// <param name="target">object whose properties the theme changes</param>
    /// <param name="theme">theme being applied</param>
    /// <param name="properties">names of the properties the custom style changes</param>
    /// <exception cref="ArgumentException">when <paramref name="target" /> has no property of the given name</exception>
    public static void KeepDefaults(object target, ExTheme theme, params string[] properties)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(properties);

        var saved = Defaults.GetOrCreateValue(target);
        var descriptors = TypeDescriptor.GetProperties(target);
        foreach (var name in properties)
        {
            var property = descriptors[name]
                ?? throw new ArgumentException($"{target.GetType().Name} has no property {name}.", nameof(properties));
            if (!saved.TryGetValue(name, out var value))
            {
                saved[name] = new SavedValue(property.GetValue(target), !property.ShouldSerializeValue(target));
                continue;
            }

            if (theme.Look != ExLook.System)
                continue;

            // vlastnost s resetom (zdedena alebo predvolena hodnota) sa resetuje - ak uz nastavena nie je, nemeni sa;
            // bez resetu (napr. farby stylu bunky) sa vrati povodna hodnota
            if (value.NotSet && HasReset(target, property))
            {
                if (property.CanResetValue(target))
                    property.ResetValue(target);
            }
            else
            {
                property.SetValue(target, value.Value);
            }
        }
    }

    /// <summary>
    /// Vzhlad prvku po teme: vlastny vzhlad temy prevezme, pri systemovom ostane vzhlad z navrhu (ten vrati
    /// <see cref="KeepDefaults" /> s nazvom vlastnosti Look, volany pred touto metodou).
    /// </summary>
    /// <param name="current">vzhlad prvku po <see cref="KeepDefaults" /></param>
    /// <param name="theme">pouzita tema</param>
    internal static ExLook ResolveLook(ExLook current, ExTheme theme) =>
        theme.IsHighContrast ? ExLook.System : theme.Look == ExLook.System ? current : theme.Look;

    /// <summary>
    /// Text color of a disabled control in the custom style: the text color faded towards the background, as the text of a
    /// disabled <see cref="ExButton" />.
    /// </summary>
    /// <param name="fore">text color of the enabled control</param>
    /// <param name="back">background of the control</param>
    internal static Color DisabledTextColor(Color fore, Color back)
    {
        // krytie textu 110/255 - na tmavom pozadi ostane citatelny, system by ho nakreslil takmer ciernou
        const int alpha = 110;
        static int Fade(int foreValue, int backValue) => backValue + (foreValue - backValue) * alpha / 255;
        return Color.FromArgb(Fade(fore.R, back.R), Fade(fore.G, back.G), Fade(fore.B, back.B));
    }

    private static bool HasReset(object target, PropertyDescriptor property) =>
        property.Attributes[typeof(DefaultValueAttribute)] is not null
        || target.GetType().GetMethod("Reset" + property.Name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null, Type.EmptyTypes, null) is not null;

    // hodnoty vlastnosti pred prvou temou (objekt -> nazov vlastnosti -> hodnota)
    private static readonly ConditionalWeakTable<object, Dictionary<string, SavedValue>> Defaults = new();

    /// <param name="Value">hodnota pred prvou temou</param>
    /// <param name="NotSet">vlastnost nebola nastavena (zdedena alebo predvolena) - obnovi sa cez ResetValue</param>
    private sealed record SavedValue(object? Value, bool NotSet);

    private static void Remember(Control control, ExTheme theme)
    {
        lock (RootsLock)
        {
            WatchHighContrast();
            RootThemes.Remove(control);
            RootThemes.Add(control, theme);
            Roots.RemoveAll(reference => !reference.TryGetTarget(out var target) || target.IsDisposed);
            if (!Roots.Exists(reference => reference.TryGetTarget(out var target) && target == control))
                Roots.Add(new WeakReference<Control>(control));
        }
    }

    // SystemEvents vola obsluhu na vlakne s kontextom synchronizacie, ktore ju prihlasilo (UI vlakno prvej temy)
    private static void WatchHighContrast()
    {
        if (_watching)
            return;
        _watching = true;
        _highContrast = SystemHighContrast();
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    /// <summary>
    /// Zmena nastaveni Windows: po zapnuti alebo vypnuti vysokeho kontrastu pouzije temy prvkov znova a ohlasi zmenu.
    /// </summary>
    internal static void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        var on = SystemHighContrast();
        if (on == _highContrast)
            return;
        _highContrast = on;
        if (_followHighContrast)
            Reapply();
        HighContrastChanged?.Invoke(null, EventArgs.Empty);
    }

    private static void Reapply()
    {
        var roots = new List<(Control Control, ExTheme Theme)>();
        lock (RootsLock)
        {
            foreach (var reference in Roots)
                if (reference.TryGetTarget(out var control) && !control.IsDisposed && RootThemes.TryGetValue(control, out var theme))
                    roots.Add((control, theme));
        }

        foreach (var (control, theme) in roots)
        {
            if (control.InvokeRequired)
                control.BeginInvoke((System.Windows.Forms.MethodInvoker)(() =>
                {
                    if (!control.IsDisposed)
                        Apply(control, theme);
                }));
            else
                Apply(control, theme);
        }
    }

    // SystemInformation.HighContrast si hodnotu pamata do vlastnej obsluhy zmeny nastaveni - pri zmene by bola stara
    private static bool SystemHighContrast()
    {
        if (HighContrastOverride is { } value)
            return value;

        var data = new Win32.HIGHCONTRAST { cbSize = (uint)Marshal.SizeOf<Win32.HIGHCONTRAST>() };
        return Win32.SystemParametersInfo(Win32.SPI_GETHIGHCONTRAST, data.cbSize, ref data, 0)
            && (data.dwFlags & Win32.HCF_HIGHCONTRASTON) != 0;
    }

    private static Action<Control, ExTheme>? FindHandler(Type? type)
    {
        for (; type is not null; type = type.BaseType)
            if (Handlers.TryGetValue(type, out var handler))
                return handler;

        return null;
    }
}

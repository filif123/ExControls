using ExControls.Controls;
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

namespace ExControls;

/// <summary>
/// Extended MaskedTextBox control: in the custom style it draws the border with its own color and thickness, highlighted when
/// the control has focus or is under the mouse.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(MaskedTextBox), "MaskedTextBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExMaskedTextBox.ico")]
#endif
public class ExMaskedTextBox : MaskedTextBox, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.KeepDefaults(this, theme, nameof(BackColor), nameof(ForeColor), nameof(BorderColor), nameof(HighlightColor), nameof(DisabledBorderColor),
            nameof(AccentColor));
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        if (theme.Look == ExLook.System)
            return;

        BackColor = theme.BoxBackColor;
        ForeColor = theme.BoxForeColor;
        BorderColor = theme.BorderColor;
        HighlightColor = theme.HighlightBackColor;
        DisabledBorderColor = theme.ButtonBackColor;
        AccentColor = theme.AccentColor;
    }

    private Color _borderColor;
    private int _borderThickness;

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _disabledBorderColor;
    private Color _highlightColor;
    private bool _hover;
    private bool _selected;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExMaskedTextBox" /> class in the default style.
    /// </summary>
    public ExMaskedTextBox()
    {
        BorderStyle = BorderStyle.Fixed3D;
        _borderColor = Color.DimGray;
        _highlightColor = SystemColors.Highlight;
        _borderThickness = 1;
        _disabledBorderColor = SystemColors.InactiveBorder;

        Invalidate();
    }

    /// <summary>
    /// Color of the TextBox's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "DimGray")]
    [ExDescription("Color of the TextBox's border.")]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (_borderColor == value)
                return;
            _borderColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Color of the TextBox's border when it is disabled
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "InactiveBorder")]
    [ExDescription("Color of the TextBox's border when it is disabled.")]
    public Color DisabledBorderColor
    {
        get => _disabledBorderColor;
        set
        {
            if (_disabledBorderColor == value)
                return;
            _disabledBorderColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Color of the border of TextBox when mouse is over the Control
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Highlight")]
    [ExDescription("Color of the border of TextBox when mouse is over the Control.")]
    public Color HighlightColor
    {
        get => _highlightColor;
        set
        {
            if (_highlightColor == value)
                return;
            _highlightColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Border of the text box with focus in the Windows 10 look, its bottom line in the Windows 11 look (<see cref="Look" />).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 103, 192")]
    [ExDescription("Border of the text box with focus in the Windows 10 look, its bottom line in the Windows 11 look.")]
    public Color AccentColor
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
            Invalidate();
        }
    } = ExColors.Windows11Accent;

    /// <summary>
    /// Width of the TextBox's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(1)]
    [ExDescription("Width of the TabControl's border.")]
    public int BorderThickness
    {
        get => _borderThickness;
        set
        {
            if (_borderThickness == value)
                return;
            _borderThickness = value;
            Invalidate();
        }
    }

    /// <inheritdoc />
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(ExLook.System)]
    [ExDescription("Look of the control: Windows draws it (System) or it draws itself like a Windows 10 or Windows 11 control.")]
    public ExLook Look
    {
        get => _look;
        set
        {
            if (_look == value)
                return;
            var wasSystem = IsSystemLook;
            _look = value;
            if (wasSystem != IsSystemLook)
            {
                BorderStyle = IsSystemLook ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
            }

            Invalidate();
            OnLookChanged();
        }
    }

    /// <summary>Occurs when the <see cref="Look" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the Look property changes.")]
    public event EventHandler? LookChanged;

    /// <summary>Raises the <see cref="LookChanged" /> event.</summary>
    protected virtual void OnLookChanged() => LookChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>
    /// Gets or sets whether Windows draws the control. Obsolete: use <see cref="Look" />; <see langword="false" /> keeps
    /// a custom look or sets the look of the running Windows version.
    /// </summary>
    [Obsolete(ExLookCompat.DefaultStyleMessage)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool DefaultStyle
    {
        get => IsSystemLook;
        set => Look = ExLookCompat.FromDefaultStyle(value, Look);
    }

    /// <summary>Occurs when the <see cref="Look" /> property changes. Obsolete: use <see cref="LookChanged" />.</summary>
    [Obsolete(ExLookCompat.DefaultStyleChangedMessage)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public event EventHandler? DefaultStyleChanged
    {
        add => LookChanged += value;
        remove => LookChanged -= value;
    }

    /// <inheritdoc />
    protected override void OnCreateControl()
    {
        base.OnCreateControl();

        if (!IsSystemLook)
        {
            SetStyle(ControlStyles.Opaque, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
        }
    }

    /// <inheritdoc />
    protected override void WndProc(ref Message m)
    {
        if (!IsSystemLook && m.Msg == (int)Win32.WM.PAINT)
        {
            base.WndProc(ref m);
            PaintInternal(ref m);
            return;
        }

        if (!IsSystemLook && m.Msg == (int)Win32.WM.NCPAINT)
            return;

        base.WndProc(ref m);
    }

    private void PaintInternal(ref Message m)
    {
        var state = !Enabled ? ExControlState.Disabled
            : (_hover ? ExControlState.Hot : ExControlState.Normal) | (_selected ? ExControlState.Focused : ExControlState.Normal);
        var colors = new BoxColors(BorderColor, HighlightColor, DisabledBorderColor, BackColor, ForeColor, AccentColor);
        ExRenderer.PaintNonClient(this, (g, bounds) => ExRenderer.For(Look).DrawEditFrame(g, bounds, BorderThickness, state, colors));

        m.Result = IntPtr.Zero;
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (IsSystemLook)
            return;

        if (!_hover)
        {
            _hover = true;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (IsSystemLook)
            return;

        if (_hover && !_selected)
        {
            _hover = false;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        if (IsSystemLook)
            return;

        if (!_selected)
        {
            _hover = true;
            _selected = true;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        if (IsSystemLook)
            return;

        if (_selected)
        {
            _hover = false;
            _selected = false;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnEnter(EventArgs e)
    {
        base.OnEnter(e);
        if (IsSystemLook)
            return;

        if (!_selected)
        {
            _hover = true;
            _selected = true;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnLeave(EventArgs e)
    {
        base.OnLeave(e);
        if (IsSystemLook)
            return;

        if (_selected)
        {
            _hover = false;
            _selected = false;
            Invalidate();
        }
    }
}
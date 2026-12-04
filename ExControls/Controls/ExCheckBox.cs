using ExControls.Controls;

// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable EventNeverSubscribedTo.Global
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global

namespace ExControls;

/// <summary>
/// Extended CheckBox control: in the custom style it draws the box, the check mark and the text itself with its own colors,
/// including the text color of a disabled check box.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(CheckBox), "CheckBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExCheckBox.ico")]
#endif
[Designer("ExControls.Designers.ExCheckBoxDesigner, ExControls")]
public class ExCheckBox : CheckBox, IExControl, ICheckableExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.KeepDefaults(this, theme, nameof(BorderColor), nameof(BoxBackColor), nameof(MarkColor), nameof(HighlightColor),
            nameof(AccentColor), nameof(AccentForeColor));
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        if (theme.Look == ExLook.System)
            return;

        BorderColor = theme.BorderColor;
        BoxBackColor = theme.BoxBackColor;
        MarkColor = theme.MarkColor;
        HighlightColor = theme.HighlightBackColor;
        AccentColor = theme.AccentColor;
        AccentForeColor = theme.AccentForeColor;
    }

    private const int BoxOffset = 3;

    private Color _borderColor;
    private Color _boxBackColor;
    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _disabledForeColor;
    private Color _highlightColor;

    private bool _hover;
    private Color _markColor;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExCheckBox" /> class in the default style.
    /// </summary>
    public ExCheckBox()
    {
        _borderColor = Color.Black;
        _markColor = Color.Black;
        _boxBackColor = Color.White;
        _highlightColor = SystemColors.Highlight;
        _disabledForeColor = Color.DimGray;

        Invalidate();
    }

    /// <summary>
    /// Color of the CheckBox's text and box when the Control is disabled
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "DimGray")]
    [ExDescription("Color of the CheckBox's text and box when the Control is disabled.")]
    public Color DisabledForeColor
    {
        get => _disabledForeColor;
        set
        {
            if (_disabledForeColor == value)
                return;
            _disabledForeColor = value;
            Invalidate();
            OnDisabledForeColorChanged();
        }
    }

    /// <summary>
    /// Color of the CheckBox's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Color of the CheckBox's border.")]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (_borderColor == value)
                return;
            _borderColor = value;
            Invalidate();
            OnBorderColorChanged();
        }
    }

    /// <summary>
    /// Color of the CheckBox's mark
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Color of the CheckBox's mark.")]
    public Color MarkColor
    {
        get => _markColor;
        set
        {
            if (_markColor == value)
                return;
            _markColor = value;
            Invalidate();
            OnMarkColorChanged();
        }
    }

    /// <summary>
    /// Background color of CheckBox's square
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Background color of CheckBox's square.")]
    public Color BoxBackColor
    {
        get => _boxBackColor;
        set
        {
            if (_boxBackColor == value)
                return;
            _boxBackColor = value;
            Invalidate();
            OnBoxBackColorChanged();
        }
    }

    /// <summary>
    /// Color of the border and mark of CheckBox when mouse is over the Control.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Highlight")]
    [ExDescription("Color of the border and mark of CheckBox when mouse is over the Control.")]
    public Color HighlightColor
    {
        get => _highlightColor;
        set
        {
            if (_highlightColor == value)
                return;
            _highlightColor = value;
            Invalidate();
            OnHighlightColorChanged();
        }
    }

    /// <summary>
    /// Fill of a checked box in the Windows 11 look, border and mark under the mouse in the Windows 10 look (<see cref="Look" />).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 103, 192")]
    [ExDescription("Fill of a checked box in the Windows 11 look, border and mark under the mouse in the Windows 10 look.")]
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
    /// Mark on the <see cref="AccentColor" /> fill in the Windows 11 look (<see cref="Look" />).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "White")]
    [ExDescription("Mark on the accent fill in the Windows 11 look.")]
    public Color AccentForeColor
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
            Invalidate();
        }
    } = Color.White;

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
            _look = value;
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

    /// <summary>Occurs when the <see cref="DisabledForeColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the DisabledForeColor property changes.")]
    public event EventHandler? DisabledForeColorChanged;

    /// <summary>Occurs when the <see cref="BorderColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the BorderColor property changes.")]
    public event EventHandler? BorderColorChanged;

    /// <summary>Occurs when the <see cref="MarkColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the MarkColor property changes.")]
    public event EventHandler? MarkColorChanged;

    /// <summary>Occurs when the <see cref="BoxBackColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the BoxBackColor property changes.")]
    public event EventHandler? BoxBackColorChanged;

    /// <summary>Occurs when the <see cref="HighlightColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the HighlightColor property changes.")]
    public event EventHandler? HighlightColorChanged;

    /// <inheritdoc />
    protected override void OnCreateControl()
    {
        base.OnCreateControl();

        if (!IsSystemLook)
        {
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
        }
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs pevent)
    {
        if (IsSystemLook)
        {
            base.OnPaint(pevent);
            return;
        }

        pevent.Graphics.Clear(BackColor);

        var renderer = ExRenderer.For(Look);
        var rects = ExButtonRenderer.GetBoxAndTextRectangle(pevent.Graphics, this, renderer.GetCheckBoxSize(DeviceDpi / 96f).Width, BoxOffset);
        TextRenderer.DrawText(pevent.Graphics, Text, Font, rects.TextRectangle.Location, Enabled ? ForeColor : DisabledForeColor);

        var state = _hover ? ExControlState.Hot : Enabled ? ExControlState.Normal : ExControlState.Disabled;
        renderer.DrawCheckBox(pevent.Graphics, rects.BoxRectangle, CheckState, state,
            new CheckColors(BorderColor, BoxBackColor, MarkColor, HighlightColor, DisabledForeColor, AccentColor, AccentForeColor));
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs eventargs)
    {
        base.OnMouseEnter(eventargs);

        if (!_hover)
        {
            _hover = true;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs eventargs)
    {
        base.OnMouseLeave(eventargs);

        if (_hover)
        {
            _hover = false;
            Invalidate();
        }
    }

    /// <summary>Raises the <see cref="DisabledForeColorChanged" /> event.</summary>
    protected virtual void OnDisabledForeColorChanged()
    {
        DisabledForeColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="BorderColorChanged" /> event.</summary>
    protected virtual void OnBorderColorChanged()
    {
        BorderColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="MarkColorChanged" /> event.</summary>
    protected virtual void OnMarkColorChanged()
    {
        MarkColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="BoxBackColorChanged" /> event.</summary>
    protected virtual void OnBoxBackColorChanged()
    {
        BoxBackColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="HighlightColorChanged" /> event.</summary>
    protected virtual void OnHighlightColorChanged()
    {
        HighlightColorChanged?.Invoke(this, EventArgs.Empty);
    }
}
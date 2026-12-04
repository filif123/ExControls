using ExControls.Controls;
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace ExControls;

/// <summary>
/// Extended Button control. In the Windows 10 and Windows 11 looks (<see cref="ExButton.Look" />) it is drawn like a Win32
/// button of that Windows version (square or rounded), whose hover, pressed and default states come from
/// <see cref="ExButton.AccentColor" />; <see cref="ExButton.ExFlatAppearance" /> can override the colors of the states.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(Button), "Button.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExButton.ico")]
#endif
public class ExButton : Button, IExControl, IThemeable
{
    /// <inheritdoc />
    public virtual void ApplyTheme(ExTheme theme)
    {
        ExThemer.KeepDefaults(this, theme, nameof(BackColor), nameof(ForeColor), nameof(UseVisualStyleBackColor), nameof(AccentColor));
        ExThemer.KeepDefaults(ExFlatAppearance, theme, nameof(ExFlatAppearance.BorderColor));
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        if (theme.Look == ExLook.System)
            return;

        BackColor = theme.ButtonBackColor;
        ForeColor = theme.ButtonForeColor;
        ExFlatAppearance.BorderColor = theme.BorderColor;
        AccentColor = theme.AccentColor;
    }

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    // FlatStyle z navrhara alebo kodu - plati, ked ma tlacidlo predvoleny vzhlad
    private FlatStyle _flatStyle = FlatStyle.Standard;
    private ExFlatButtonAppearance? _appearance;
    // stav pre vzhlady Windows 10 a 11 (vyplne stavov kresli WinForms z FlatAppearance, tvar a okraj renderer)
    private bool _hot;
    private bool _mouseDown;
    private bool _spaceDown;
    // WinForms kresli plochu tlacidla z BackColor - pocas kreslenia vo vzhladoch Windows 10 a 11 dostane plochu vzhladu
    private bool _paintingFace;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExButton" /> class.
    /// </summary>
    public ExButton()
    {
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
                base.FlatStyle = IsSystemLook ? _flatStyle : FlatStyle.Flat;
            }

            SyncFlatAppearance();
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

    /// <summary>
    /// Gets or sets the flat style appearance of the button. Unless <see cref="Look" /> is <see cref="ExLook.System" />,
    /// the style is always <see cref="System.Windows.Forms.FlatStyle.Flat" />.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public new FlatStyle FlatStyle
    {
        get => base.FlatStyle;
        set
        {
            _flatStyle = value;
            base.FlatStyle = IsSystemLook ? value : FlatStyle.Flat;
        }
    }

    /// <summary>
    /// Do not use: the appearance of the button is set by its style and <see cref="ExFlatAppearance" />.
    /// </summary>
    [Browsable(false)]
    [Obsolete("ExButton does not use FlatAppearance - the appearance is set by its style.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new FlatButtonAppearance FlatAppearance => base.FlatAppearance;

    /// <summary>
    /// Border of the default button and of the button under the mouse in the Windows 10 and Windows 11 looks
    /// (<see cref="Look" />); the background under the mouse and of the pressed button is tinted with it.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 103, 192")]
    [ExDescription("Border of the default button and of the button under the mouse in the Windows 10 and Windows 11 looks.")]
    public Color AccentColor
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
            SyncFlatAppearance();
            Invalidate();
        }
    } = ExColors.Windows11Accent;

    /// <summary>
    /// Gets the border of the button and the colors that override the states derived from <see cref="AccentColor" /> in the
    /// Windows 10 and Windows 11 looks (<see cref="Look" />): an empty color keeps the derived one.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonFlatAppearance")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public ExFlatButtonAppearance ExFlatAppearance
    {
        get
        {
            _appearance ??= new ExFlatButtonAppearance(this);
            return _appearance;
        }
    }

    /// <inheritdoc />
    /// <remarks>
    /// In the Windows 10 and Windows 11 looks a system button color (<see cref="SystemColors.Control" />,
    /// <see cref="SystemColors.ButtonFace" />) draws the button face of that Windows version: gray darker than the panel
    /// in Windows 10, almost white in Windows 11.
    /// </remarks>
    public override Color BackColor
    {
        get => _paintingFace ? ExRenderer.For(Look).Face(base.BackColor) : base.BackColor;
        set => base.BackColor = value;
    }

    /// <summary>
    /// Text color of a disabled button in the custom style: <see cref="Control.ForeColor" /> faded towards <see cref="Control.BackColor" />.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DisabledForeColor
    {
        get
        {
            return ExThemer.DisabledTextColor(ForeColor, BackColor);
        }
    }

    /// <summary>
    /// Transfers the colors of the look to the flat button of WinForms: in the Windows 10 and Windows 11 looks the fills of
    /// the hover and pressed states from the renderer and no border (the renderer draws it), in the system look with
    /// <see cref="FlatStyle" /> Flat the colors of <see cref="ExFlatAppearance" />.
    /// </summary>
    internal void SyncFlatAppearance()
    {
        var flat = base.FlatAppearance;
        if (!IsSystemLook)
        {
            var renderer = ExRenderer.For(Look);
            var colors = ButtonColors();
            flat.BorderSize = 0;
            flat.MouseOverBackColor = renderer.GetButtonFill(ExControlState.Hot, colors);
            flat.MouseDownBackColor = renderer.GetButtonFill(ExControlState.Pressed | ExControlState.Hot, colors);
            return;
        }

        flat.BorderSize = ExFlatAppearance.BorderSize;
        flat.BorderColor = ExFlatAppearance.BorderColor;
        flat.MouseOverBackColor = ExFlatAppearance.MouseOverBackColor;
        flat.MouseDownBackColor = ExFlatAppearance.MouseDownBackColor;
    }

    private ButtonColors ButtonColors()
    {
        var appearance = ExFlatAppearance;
        var border = appearance.BorderColor;
        return new ButtonColors(BackColor, border.IsEmpty ? ExColors.Blend(BackColor, ForeColor, 0.2) : border, AccentColor,
            Parent?.BackColor ?? BackColor, appearance.MouseOverBackColor, appearance.MouseDownBackColor, appearance.MouseOverBorderColor,
            appearance.MouseDownBorderColor, appearance.FocusBorderColor, appearance.BorderSize);
    }

    private ExControlState ButtonState()
    {
        if (!Enabled)
            return ExControlState.Disabled;

        var state = _hot ? ExControlState.Hot : ExControlState.Normal;
        if ((_mouseDown && _hot) || _spaceDown)
            state |= ExControlState.Pressed;
        if (IsDefault)
            state |= ExControlState.Default;
        if (Focused)
            state |= ExControlState.Focused;
        return state;
    }

    /// <inheritdoc />
    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        SyncFlatAppearance();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs pevent)
    {
        _paintingFace = !IsSystemLook;
        try
        {
            base.OnPaint(pevent);
        }
        finally
        {
            _paintingFace = false;
        }

        if (IsSystemLook)
            return;

        var renderer = ExRenderer.For(Look);
        if (!Enabled && Text.Length > 0 && Image is null && BackgroundImage is null)
        {
            // WinForms berie farbu neaktivneho textu z tmavsieho odtiena pozadia - na tmavom pozadi by bol takmer cierny
            var area = Rectangle.Inflate(ClientRectangle, -1, -1);
            var fill = renderer.GetButtonFill(ExControlState.Disabled, ButtonColors());
            using (var brush = new SolidBrush(fill))
                pevent.Graphics.FillRectangle(brush, area);

            var text = new Rectangle(area.X + Padding.Left, area.Y + Padding.Top, area.Width - Padding.Horizontal, area.Height - Padding.Vertical);
            TextRenderer.DrawText(pevent.Graphics, Text, Font, text, ExThemer.DisabledTextColor(ForeColor, fill), TextFlags());
        }

        renderer.DrawButtonFrame(pevent.Graphics, ClientRectangle, ButtonState(), ButtonColors(), DeviceDpi / 96f);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs mevent)
    {
        base.OnMouseMove(mevent);
        // stlacene tlacidlo, z ktoreho mys odisla, nie je stlacene (ako tlacidlo Windows)
        var hot = ClientRectangle.Contains(mevent.Location);
        if (hot == _hot)
            return;
        _hot = hot;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs kevent)
    {
        base.OnKeyDown(kevent);
        if (kevent.KeyCode != Keys.Space || _spaceDown)
            return;
        _spaceDown = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnKeyUp(KeyEventArgs kevent)
    {
        base.OnKeyUp(kevent);
        if (kevent.KeyCode != Keys.Space || !_spaceDown)
            return;
        _spaceDown = false;
        Invalidate();
    }

    private TextFormatFlags TextFlags()
    {
        var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;
        if (!UseMnemonic)
            flags |= TextFormatFlags.NoPrefix;
        else if (!ShowKeyboardCues)
            flags |= TextFormatFlags.HidePrefix;

        const ContentAlignment right = ContentAlignment.TopRight | ContentAlignment.MiddleRight | ContentAlignment.BottomRight;
        const ContentAlignment center = ContentAlignment.TopCenter | ContentAlignment.MiddleCenter | ContentAlignment.BottomCenter;
        const ContentAlignment bottom = ContentAlignment.BottomLeft | ContentAlignment.BottomCenter | ContentAlignment.BottomRight;
        const ContentAlignment middle = ContentAlignment.MiddleLeft | ContentAlignment.MiddleCenter | ContentAlignment.MiddleRight;
        flags |= (TextAlign & right) != 0 ? TextFormatFlags.Right : (TextAlign & center) != 0 ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left;
        flags |= (TextAlign & bottom) != 0 ? TextFormatFlags.Bottom : (TextAlign & middle) != 0 ? TextFormatFlags.VerticalCenter : TextFormatFlags.Top;
        return flags;
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        base.OnMouseDown(mevent);
        if (mevent.Button != MouseButtons.Left)
            return;
        _mouseDown = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        base.OnMouseUp(mevent);
        if (mevent.Button != MouseButtons.Left)
            return;
        _mouseDown = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hot = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hot = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        _spaceDown = false;
        Invalidate();
    }
}

using ExControls.Controls;
// ReSharper disable UnusedMember.Global
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global

namespace ExControls;

/// <summary>
/// Extended RichTextBox control: in the custom style it draws the border with its own color and thickness, highlighted when
/// the control has focus or is under the mouse, and uses its own colors when disabled.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(RichTextBox), "RichTextBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExRichTextBox.ico")]
#endif
public class ExRichTextBox : RichTextBox, IExControl, IThemeable
{
    private Color _borderColor;
    private BorderStyle _borderStyle;
    private int _borderThickness;
    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _disabledBackColor;
    private Color _disabledBorderColor;
    private Color _disabledForeColor;
    private Color _highlightColor;

    private bool _hover;
    private bool _selected;

    /// <summary>
    /// Switches the box to the custom style and sets its colors by the theme. A box designed in the custom style keeps it also
    /// in the system style, a box without a border in the design stays in the default style (with the theme colors), so that
    /// it doesn't get a border.
    /// </summary>
    /// <param name="theme">theme to apply</param>
    public void ApplyTheme(ExTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        ExThemer.KeepDefaults(this, theme, nameof(Look), nameof(BackColor), nameof(ForeColor), nameof(BorderColor),
            nameof(HighlightColor), nameof(DisabledBorderColor), nameof(DisabledBackColor));
        // bez okraja ostava systemovy vzhlad - vlastny vzhlad kresli len okraj
        if (BorderStyle != BorderStyle.None)
            Look = ExThemer.ResolveLook(Look, theme);
        this.SetDarkScrollBars(theme.DarkScrollBars);
        if (theme.Look == ExLook.System)
            return;

        BackColor = theme.BoxBackColor;
        ForeColor = theme.BoxForeColor;
        BorderColor = theme.BorderColor;
        HighlightColor = theme.HighlightBackColor;
        DisabledBorderColor = theme.ButtonBackColor;
        DisabledBackColor = theme.PanelBackColor;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExRichTextBox" /> class.
    /// </summary>
    public ExRichTextBox()
    {
        _borderStyle = base.BorderStyle;
        _borderColor = Color.DimGray;
        _highlightColor = SystemColors.Highlight;
        _borderThickness = 1;
        _disabledBorderColor = SystemColors.InactiveBorder;
        _disabledBackColor = SystemColors.Control;
        _disabledForeColor = SystemColors.GrayText;

        Invalidate();
    }

    /// <summary>
    /// Gets or sets the border style of the rich text box in the default style. When <see cref="Look" /> is
    /// <see langword="false" />, the native border is <see cref="System.Windows.Forms.BorderStyle.None" />, because the control
    /// draws its own border; the value is kept and used again when <see cref="Look" /> is turned back on.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public new BorderStyle BorderStyle
    {
        get => _borderStyle;
        set
        {
            if (_borderStyle == value)
                return;

            _borderStyle = value;
            if (IsSystemLook)
                base.BorderStyle = value;
        }
    }

    /// <summary>
    /// Color of the RichTextBox's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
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
    /// Color of the RichTextBox's border when it is disabled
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
    /// Background color of the RichTextBox when it is disabled
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Control")]
    [ExDescription("Background color of the TextBox's when it is disabled.")]
    public Color DisabledBackColor
    {
        get => _disabledBackColor;
        set
        {
            if (_disabledBackColor == value)
                return;
            _disabledBackColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Foreground color of the RichTextBox when it is disabled
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "GrayText")]
    [ExDescription("Foreground color of the TextBox's when it is disabled.")]
    public Color DisabledForeColor
    {
        get => _disabledForeColor;
        set
        {
            if (_disabledForeColor == value)
                return;
            _disabledForeColor = value;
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
    /// Width of the RichTextBox's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(1)]
    [ExDescription("Width of the TextBox's border.")]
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
                // vlastny vzhlad kresli ramik sam, systemovy vrati ramik z BorderStyle
                base.BorderStyle = IsSystemLook ? _borderStyle : BorderStyle.None;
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
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);

        if (!IsSystemLook && m.Msg == Win32.WM.PAINT.ToInt())
        {
            // Graphics z FromHwnd patri tomuto kodu (PaintEventArgs ho nevlastni) - uvolni ho using
            using var graphics = Graphics.FromHwnd(Handle);
            using var args = new PaintEventArgs(graphics, ClientRectangle);
            OnPaint(args);
            if (!IsSystemLook)
                m.Result = IntPtr.Zero;
        }
    }

    /// <summary>Raises the <see cref="System.Windows.Forms.Control.Paint" /> event.</summary>
    /// <param name="e">A <see cref="System.Windows.Forms.PaintEventArgs" /> that contains the event data. </param>
    protected override void OnPaint(PaintEventArgs e)
    {
        if (IsSystemLook)
            return;

        if (!Enabled)
        {
            using var background = new SolidBrush(DisabledBackColor);
            e.Graphics.FillRectangle(background, ClientRectangle);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, DisabledForeColor, DisabledBackColor, TextFormatFlags.TextBoxControl);
        }

        var border = _hover || _selected ? HighlightColor : BorderColor;
        var rec = e.ClipRectangle;
        rec.Height -= 1;
        rec.Width -= 1;

        using var pen = new Pen(border, BorderThickness);
        e.Graphics.DrawRectangle(pen, rec);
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

    /// <summary>Raises the <see cref="System.Windows.Forms.RichTextBox.HScroll" /> event.</summary>
    /// <param name="e">An <see cref="System.EventArgs" /> that contains the event data. </param>
    protected override void OnHScroll(EventArgs e)
    {
        base.OnHScroll(e);
        if (!IsSystemLook) Invalidate();
    }

    /// <summary>Raises the <see cref="System.Windows.Forms.RichTextBox.VScroll" /> event.</summary>
    /// <param name="e">An <see cref="System.EventArgs" /> that contains the event data. </param>
    protected override void OnVScroll(EventArgs e)
    {
        base.OnVScroll(e);
        if (!IsSystemLook) Invalidate();
    }
}
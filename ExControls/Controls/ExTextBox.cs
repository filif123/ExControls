using ExControls.Controls;

// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace ExControls;

/// <summary>
/// Extended TextBox control: in the custom style it draws the border with its own color and thickness, highlighted when the
/// control has focus or is under the mouse, and uses its own colors when disabled; it can show a hint text and dark scroll bars.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(TextBox), "TextBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExTextBox.ico")]
#endif
[Designer("ExControls.Designers.ExTextBoxDesigner, ExControls")]
[DefaultProperty(nameof(Text))]
[DefaultEvent(nameof(TextChanged))]
public class ExTextBox : TextBox, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        BackColor = theme.BoxBackColor;
        ForeColor = theme.BoxForeColor;
        BorderColor = theme.BorderColor;
        HighlightColor = theme.HighlightBackColor;
        AccentColor = theme.AccentColor;
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        DisabledBorderColor = theme.ButtonBackColor;
        DisabledBackColor = theme.PanelBackColor;
        UseDarkScrollBar = theme.DarkScrollBars;
    }


    private Color _borderColor;
    private int _borderThickness;

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _disabledBackColor;
    private Color _disabledBorderColor;
    private Color _disabledForeColor;
    private Color _highlightColor;
    private Color _hintForeColor;
    private string? _hintText;
    private bool _hover;
    private bool _selected;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExTextBox" /> class in the default style.
    /// </summary>
    public ExTextBox()
    {
        _borderColor = Color.DimGray;
        _highlightColor = SystemColors.Highlight;
        _borderThickness = 1;
        _disabledBorderColor = SystemColors.InactiveBorder;
        _disabledBackColor = SystemColors.Control;
        _disabledForeColor = SystemColors.GrayText;
        _hintText = null;
        _hintForeColor = SystemColors.GrayText;
        Invalidate();
    }

    /// <summary>
    /// Color of the TextBox's border.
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
    /// Color of the TextBox's border when it is disabled.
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
    /// Background color of the TextBox when it is disabled.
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
    /// Foreground color of the TextBox when it is disabled.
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
    /// Color of the border of TextBox when mouse is over the Control.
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
    /// Width of the TextBox's border.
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

    /// <summary>
    /// Hint text for TextBox.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("Hint text for TextBox.")]
    [DefaultValue(null)]
    public string? HintText
    {
        get => _hintText;
        set
        {
            if (_hintText == value)
                return;
            _hintText = value;
            Invalidate();
        }
    }

    /// <summary>
    /// TextBox hint foreground color.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("TextBox hint foreground color.")]
    [DefaultValue(typeof(SystemColors), "GrayText")]
    public Color HintForeColor
    {
        get => _hintForeColor;
        set
        {
            if (_hintForeColor == value)
                return;
            _hintForeColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Use dark (DarkMode_Explorer) scroll bars for the multiline TextBox.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(false)]
    [ExDescription("Use dark (DarkMode_Explorer) scroll bars.")]
    public bool UseDarkScrollBar
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
            ApplyScrollBarTheme();
        }
    }

    /// <summary>
    /// Sets the window theme by UseDarkScrollBar (the DarkMode_Explorer theme gives dark scroll bars).
    /// </summary>
    private void ApplyScrollBarTheme()
    {
        if (!IsHandleCreated || DesignMode)
            return;

        this.SetTheme(UseDarkScrollBar ? WindowsTheme.DarkExplorer : WindowsTheme.Default);
        EnsureNativeBorder();
        DrawBorder();
    }

    /// <inheritdoc />
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (UseDarkScrollBar)
            ApplyScrollBarTheme();
        else
            EnsureNativeBorder();
    }

    /// <summary>
    /// A themed Edit (comctl32 v6, Windows 11) removes WS_BORDER when the window is created and draws the border itself in the
    /// client area - the non-client area is then empty and the scroll bar reaches the edge of the window, so it covers our
    /// border. WS_BORDER is therefore restored so that the system reserves a real 1 px frame and the scroll bar stays inside it.
    /// </summary>
    private void EnsureNativeBorder()
    {
        if (IsSystemLook || !IsHandleCreated || DesignMode)
            return;

        var style = (uint)Win32.GetWindowLongPtr(Handle, Win32.GWL_STYLE).ToInt64();
        if ((style & (uint)Win32.WindowStyles.WS_BORDER) != 0)
            return;

        _ = Win32.SetWindowLong(Handle, Win32.GWL_STYLE, style | (uint)Win32.WindowStyles.WS_BORDER);
        Win32.SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0,
            Win32.SetWindowPosFlags.FrameChanged | Win32.SetWindowPosFlags.IgnoreMove | Win32.SetWindowPosFlags.IgnoreResize
            | Win32.SetWindowPosFlags.IgnoreZOrder | Win32.SetWindowPosFlags.DoNotActivate);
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
    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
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
        if (!IsSystemLook && m.Msg == (int)Win32.WM.PAINT && m.WParam == IntPtr.Zero && IsHandleCreated)
        {
            PaintBuffered(ref m);
            return;
        }

        if (!IsSystemLook && m.Msg == (int)Win32.WM.ERASEBKGND)
        {
            // Pozadie vyplni Edit v PaintBuffered, mazanie priamo na obrazovke by len blikalo.
            m.Result = (IntPtr)1;
            return;
        }

        base.WndProc(ref m);

        if (!IsSystemLook && m.Msg == (int)Win32.WM.THEMECHANGED)
            EnsureNativeBorder();

        if (!IsSystemLook && m.Msg == (int)Win32.WM.NCPAINT)
        {
            // Neklientsku oblast (ramik + scrollbary) necha vykreslit system a az potom sa cez systemovy ramik
            // nakresli vlastny. Ak by sa WM_NCPAINT zahodil, scrollbary by sa nevykreslili, kym ich edit sam neprekresli.
            DrawBorder();
            return;
        }

        if (m.Msg == (int)Win32.WM.PAINT)
            DrawHint(Graphics.FromHwnd(m.HWnd));
    }

    private const int PrfClient = 0x0004;
    private const int PrfEraseBkgnd = 0x0008;

    /// <summary>
    /// WM_PAINT without flicker: Edit draws its content (including its themed inner border) through WM_PRINTCLIENT into
    /// a buffer, the border is painted over in it (OnPaint) and a single blit goes to the screen. Drawing directly to the screen
    /// (Edit and then us) made the inner border flicker on hover.
    /// </summary>
    private void PaintBuffered(ref Message m)
    {
        var hdc = Win32.BeginPaint(m.HWnd, out var ps);
        try
        {
            var client = ClientRectangle;
            if (client.Width > 0 && client.Height > 0)
            {
                using var buffer = BufferedGraphicsManager.Current.Allocate(hdc, client);
                // Multiline Edit vyplni len formatovaci obdlznik, pas medzi nim a okrajom by ostal z bufferu cierny
                buffer.Graphics.Clear(Enabled ? BackColor : DisabledBackColor);
                var memHdc = buffer.Graphics.GetHdc();
                try
                {
                    _ = Win32.SendMessage(Handle, (uint)Win32.WM.PRINTCLIENT, memHdc, (IntPtr)(PrfClient | PrfEraseBkgnd));
                }
                finally
                {
                    buffer.Graphics.ReleaseHdc(memHdc);
                }

                OnPaint(new PaintEventArgs(buffer.Graphics, client));
                buffer.Render(hdc);
            }
        }
        finally
        {
            Win32.EndPaint(m.HWnd, ref ps);
        }

        m.Result = IntPtr.Zero;
    }

    /// <summary>
    /// Draws the custom border into the non-client area of the window (over the system BorderStyle.FixedSingle border).
    /// </summary>
    private void DrawBorder()
    {
        var state = BorderState();
        var colors = BorderColors();
        ExRenderer.PaintNonClient(this, (g, bounds) => ExRenderer.For(Look).DrawEditFrame(g, bounds, BorderThickness, state, colors));
    }

    private ExControlState BorderState() => !Enabled ? ExControlState.Disabled
        : (_hover ? ExControlState.Hot : ExControlState.Normal) | (_selected ? ExControlState.Focused : ExControlState.Normal);

    private BoxColors BorderColors() =>
        new(BorderColor, HighlightColor, DisabledBorderColor, Enabled ? BackColor : DisabledBackColor, ForeColor, AccentColor);

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        DrawHint(e.Graphics);

        if (IsSystemLook) 
            return;

        if (!Enabled)
        {
            using var back = new SolidBrush(DisabledBackColor);
            e.Graphics.FillRectangle(back, ClientRectangle);
            ExRenderer.For(Look).DrawEditInnerFrame(e.Graphics, new Rectangle(Point.Empty, ClientSize), BorderState(), BorderColors());
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, DisabledForeColor, DisabledBackColor, ConvertAligment(TextAlign));
        }
        else if (IsHandleCreated)
        {
            // Tematicky Edit si kresli vlastny 1px ramik po okraji klientskej oblasti (kvoli nemu odstranil WS_BORDER,
            // pozri EnsureNativeBorder) - prekryje sa farbou pozadia (vo vzhlade Windows 11 aj s ciarou fokusu),
            // nas ramik je v neklientskej oblasti.
            ExRenderer.For(Look).DrawEditInnerFrame(e.Graphics, new Rectangle(Point.Empty, ClientSize), BorderState(), BorderColors());
        }

        DrawBorder();
    }

    /// <summary>
    /// Draws the hint text when the text box is empty and does not have focus.
    /// </summary>
    /// <param name="g">The graphics to draw on.</param>
    protected virtual void DrawHint(Graphics g)
    {
        if (!Focused && string.IsNullOrEmpty(Text) && !string.IsNullOrEmpty(HintText))
            TextRenderer.DrawText(g, HintText, Font, ClientRectangle, HintForeColor, BackColor, ConvertAligment(TextAlign));
    }

    internal static TextFormatFlags ConvertAligment(HorizontalAlignment alignment)
    {
        return alignment switch
        {
            HorizontalAlignment.Center => TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter,
            HorizontalAlignment.Right => TextFormatFlags.VerticalCenter | TextFormatFlags.Right,
            _ => TextFormatFlags.VerticalCenter | TextFormatFlags.Left
        };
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


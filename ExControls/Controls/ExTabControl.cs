using System.Runtime.InteropServices;
using ExControls.Controls;
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedAutoPropertyAccessor.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable EventNeverSubscribedTo.Global

namespace ExControls;

/// <summary>
/// Extended TabControl control: in the custom style it draws the tab headers and the border with its own colors for the normal,
/// active and highlighted tabs.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(TabControl), "TabControl.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExTabControl.ico")]
#endif
[DefaultProperty(nameof(TabPages))]
public class ExTabControl : TabControl, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.Apply(Controls, theme);
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        BackColor = theme.PanelBackColor;
        ForeColor = theme.PanelForeColor;
        HeaderBackColor = theme.BoxBackColor;
        HeaderForeColor = theme.BoxForeColor;
        ActiveHeaderBackColor = theme.PanelBackColor;
        ActiveHeaderForeColor = theme.PanelForeColor;
        BorderColor = theme.BorderColor;
        HighlightBackColor = theme.ButtonBackColor;
        HighlightForeColor = theme.ButtonForeColor;
    }

    // ReSharper disable InconsistentNaming
    private const int TCN_FIRST = -550;
    private const int TCN_SELCHANGING = TCN_FIRST - 2;
    private const int WM_REFLECT = (int)(Win32.WM.USER + 0x1C00);
    // ReSharper restore InconsistentNaming

    private Color _activeHeaderBackColor;
    private Color _activeHeaderForeColor;

    private Color _backcolor = Color.Empty;
    private Color _borderColor;
    private int _borderThickness;

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _headerBackColor;
    private Color _headerForeColor;
    private Color _highlightBackColor;
    private Color _highlightForeColor;
    private int _hoverIndex = -1;

    // styly kreslenia vlastneho vzhladu; predvoleny vzhlad ma tie z TabControl
    private static readonly ControlStyles[] CustomPaintStyles =
        [ControlStyles.UserPaint, ControlStyles.DoubleBuffer, ControlStyles.ResizeRedraw, ControlStyles.SupportsTransparentBackColor];
    private readonly bool[] _systemPaintStyles;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExTabControl" /> class in the default style.
    /// </summary>
    public ExTabControl()
    {
        _borderColor = Color.LightGray;
        _headerForeColor = Color.Black;
        _headerBackColor = SystemColors.Control;
        _activeHeaderForeColor = Color.Black;
        _activeHeaderBackColor = Color.White;
        _highlightBackColor = SystemColors.GradientInactiveCaption;
        _highlightForeColor = Color.Black;
        _borderThickness = 1;
        _systemPaintStyles = CustomPaintStyles.Select(GetStyle).ToArray();

        Invalidate();
    }

    /// <summary>
    /// Color of the TabControl's border.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "LightGray")]
    [ExDescription("Color of the TabControl's border.")]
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
    /// Foreground color of the Tab header.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Foreground color of the Tab header.")]
    public Color HeaderForeColor
    {
        get => _headerForeColor;
        set
        {
            if (_headerForeColor == value)
                return;
            _headerForeColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Background color of the Tab header.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Control")]
    [ExDescription("Background color of the Tab header.")]
    public Color HeaderBackColor
    {
        get => _headerBackColor;
        set
        {
            if (_headerBackColor == value)
                return;
            _headerBackColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Foreground color of the active Tab header.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "White")]
    [ExDescription("Background color of the active Tab header.")]
    public Color ActiveHeaderBackColor
    {
        get => _activeHeaderBackColor;
        set
        {
            if (_activeHeaderBackColor == value)
                return;
            _activeHeaderBackColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Foreground color of the active Tab header.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Foreground color of the active Tab header.")]
    public Color ActiveHeaderForeColor
    {
        get => _activeHeaderForeColor;
        set
        {
            if (_activeHeaderForeColor == value)
                return;
            _activeHeaderForeColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Background color of the hovered Tab header.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "GradientInactiveCaption")]
    [ExDescription("Background color of the hovered Tab header.")]
    public Color HighlightBackColor
    {
        get => _highlightBackColor;
        set
        {
            if (_highlightBackColor == value)
                return;
            _highlightBackColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Foreground color of the hovered Tab header.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Foreground color of the hovered Tab header.")]
    public Color HighlightForeColor
    {
        get => _highlightForeColor;
        set
        {
            if (_highlightForeColor == value)
                return;
            _highlightForeColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Width of the TabControl's border.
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

    /// <summary>
    /// The background color used to display text and graphics in a control.
    /// </summary>
    [Browsable(true)]
    [ExDescription("The background color used to display text and graphics in a control.")]
    public override Color BackColor
    {
        get
        {
            if (_backcolor == Color.Empty)
                return Parent?.BackColor ?? DefaultBackColor;

            return _backcolor;
        }
        set
        {
            if (_backcolor == value) return;
            _backcolor = value;
            Invalidate();
            base.OnBackColorChanged(EventArgs.Empty);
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
                if (Created)
                    UpdatePaintStyles();
                DrawMode = IsSystemLook ? TabDrawMode.Normal : TabDrawMode.OwnerDrawFixed;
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

    /// <summary>
    /// Occurs as a tab is being changed
    /// </summary>
    [ExDescription("Occurs as a tab is being changed.")]
    public event EventHandler<TabPageChangeEventArgs>? SelectedIndexChanging;

    /// <inheritdoc />
    protected override void OnCreateControl()
    {
        base.OnCreateControl();
        if (!IsSystemLook)
            UpdatePaintStyles();
    }

    /// <summary>
    /// Vlastny vzhlad kresli prvok sam, predvoleny system - po zmene vzhladu za behu (tema) sa styly prepnu.
    /// </summary>
    private void UpdatePaintStyles()
    {
        for (var i = 0; i < CustomPaintStyles.Length; i++)
            SetStyle(CustomPaintStyles[i], !IsSystemLook || _systemPaintStyles[i]);
    }

    /// <inheritdoc />
    public override void ResetBackColor()
    {
        _backcolor = Color.Empty;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnParentBackColorChanged(EventArgs e)
    {
        base.OnParentBackColorChanged(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnSelectedIndexChanged(EventArgs e)
    {
        base.OnSelectedIndexChanged(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (IsSystemLook)
            return;

        var g = e.Graphics;
        g.Clear(BackColor);
        if (TabCount <= 0 || SelectedTab == null)
            return;

        var renderer = ExRenderer.For(Look);

        // plocha vybranej karty s ramom (priehladna karta ma pozadie vybranej zalozky)
        var pane = SelectedTab.Bounds;
        pane.Y++;
        pane.Inflate(3, 3);
        renderer.DrawTabPane(g, pane, BorderThickness,
            SelectedTab.BackColor == Color.Transparent ? ActiveHeaderBackColor : SelectedTab.BackColor, BorderColor);

        for (var index = 0; index < TabCount; index++)
        {
            if (index == SelectedIndex)
                continue;

            var r = GetTabRect(index);
            if (Protrudes(ClientRectangle, r))
                continue;

            r.Inflate(1, 1);
            r.Width--;
            r.Height--;
            r.Y++;
            var hot = _hoverIndex == index;
            renderer.DrawTab(g, r, false, Alignment, hot ? HighlightBackColor : HeaderBackColor, BorderColor);
            DrawTabText(g, TabPages[index], r, hot ? HighlightForeColor : HeaderForeColor, hot ? HighlightBackColor : HeaderBackColor);
        }

        // vybrana zalozka je vacsia a prekryva ram plochy
        var selected = SelectedTabBounds(GetTabRect(SelectedIndex));
        renderer.DrawTab(g, selected, true, Alignment, ActiveHeaderBackColor, BorderColor);
        DrawTabText(g, SelectedTab, selected, ActiveHeaderForeColor, ActiveHeaderBackColor);
    }

    private Rectangle SelectedTabBounds(Rectangle r) => Alignment switch
    {
        TabAlignment.Bottom => Rectangle.FromLTRB(r.Left - 1, r.Top - 1, r.Right, r.Bottom + 2),
        TabAlignment.Left => Rectangle.FromLTRB(r.Left - 2, r.Top - 1, r.Right + 1, r.Bottom),
        TabAlignment.Right => Rectangle.FromLTRB(r.Left - 1, r.Top - 1, r.Right + 2, r.Bottom),
        _ => Rectangle.FromLTRB(r.Left - 1, r.Top - 2, r.Right, r.Bottom + 1)
    };

    private void DrawTabText(Graphics g, TabPage tp, Rectangle r, Color fore, Color back)
    {
        var color = tp.Enabled ? fore : ExColors.Blend(fore, back, 0.5);
        if (Alignment is TabAlignment.Top or TabAlignment.Bottom)
        {
            // ako TabControl vo Windows (GDI); prefix & nekresli
            TextRenderer.DrawText(g, tp.Text, Font, r, color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            return;
        }

        // bocne zalozky su otocene - GDI otocenie nepodporuje, kresli GDI+
        var state = g.Save();
        try
        {
            var center = new PointF(r.Left + r.Width / 2f, r.Top + r.Height / 2f);
            g.TranslateTransform(center.X, center.Y);
            g.RotateTransform(Alignment == TabAlignment.Left ? 270 : 90);
            var rotated = new RectangleF(-r.Height / 2f, -r.Width / 2f, r.Height, r.Width);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var brush = new SolidBrush(color);
            g.DrawString(tp.Text, Font, brush, rotated, sf);
        }
        finally
        {
            g.Restore(state);
        }
    }

    private static bool Protrudes(Rectangle rec1, Rectangle rec2)
    {
        return !rec1.Contains(rec2) && rec1.IntersectsWith(rec2);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnMouseMove(e);
            return;
        }

        for (var i = 0; i < TabCount; i++)
            if (GetTabRect(i).Contains(e.Location))
            {
                if (_hoverIndex != i)
                {
                    _hoverIndex = i;
                    Invalidate();
                }

                return;
            }

        if (_hoverIndex != -1)
        {
            _hoverIndex = -1;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnMouseLeave(e);
            return;
        }

        if (_hoverIndex != -1)
        {
            _hoverIndex = -1;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == (int)(WM_REFLECT + Win32.WM.NOTIFY))
        {
            var hdr = Marshal.PtrToStructure<Win32.NMHDR>(m.LParam)!;
            if (hdr.code == TCN_SELCHANGING)
            {
                var tp = TestTab(PointToClient(Cursor.Position));
                if (tp != null)
                {
                    var e = new TabPageChangeEventArgs(SelectedTab, tp);
                    SelectedIndexChanging?.Invoke(this, e);
                    if (e.Cancel || tp.Enabled == false)
                    {
                        m.Result = new IntPtr(1);
                        return;
                    }
                }
            }
        }

        base.WndProc(ref m);
    }

    private TabPage? TestTab(Point pt)
    {
        for (var index = 0; index <= TabCount - 1; index++)
            if (GetTabRect(index).Contains(pt.X, pt.Y))
                return TabPages[index];
        return null;
    }
}

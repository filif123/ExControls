using System.Drawing.Drawing2D;
using ExControls.Controls;

// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global
// ReSharper disable EventNeverSubscribedTo.Global

namespace ExControls;

/// <summary>
/// Extended GroupBox control: in the custom style it draws the border with its own color, thickness and style, and the text
/// of a disabled group box in its own color.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(GroupBox), "GroupBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExGroupBox.ico")]
#endif
[Designer("ExControls.Designers.ExGroupBoxDesigner, ExControls")]
public class ExGroupBox : GroupBox, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.Apply(Controls, theme);
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        BackColor = theme.PanelBackColor;
        ForeColor = theme.PanelForeColor;
        BorderThickness = 1;
        BorderColor = theme.BorderColor;
    }

    private Color _borderColor;
    private int _borderThickness;

    // poloha nadpisu pri 96 dpi podla GroupBoxRenderer
    private const int CaptionTextX = 6;
    private const int CaptionGapX = 8;

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _disabledForeColor;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExGroupBox" /> class in the default style.
    /// </summary>
    public ExGroupBox()
    {
        _borderThickness = 1;
        _borderColor = Color.LightGray;
        _disabledForeColor = SystemColors.GrayText;
        Invalidate();
    }

    /// <summary>
    /// Width of the GroupBox's border.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(1)]
    [ExDescription("Width of the GroupBox's border.")]
    public int BorderThickness
    {
        get => _borderThickness;
        set
        {
            if (_borderThickness == value)
                return;
            _borderThickness = value;
            Invalidate();
            OnBorderThicknessChanged();
        }
    }

    /// <summary>
    /// Color of the GroupBox's border.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "LightGray")]
    [ExDescription("Color of the GroupBox's border.")]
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
    /// Color of the GroupBox's text when the control is disabled.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "GrayText")]
    [ExDescription("Color of the GroupBox's text when the control is disabled.")]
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
    /// Style of the GroupBox's border.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(DashStyle), "Solid")]
    [ExDescription("Style of the GroupBox's border.")]
    public DashStyle BorderStyle
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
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

    /// <summary>Occurs when the <see cref="BorderColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the BorderColor property changes.")]
    public event EventHandler? BorderColorChanged;

    /// <summary>Occurs when the <see cref="DisabledForeColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the DisabledForeColor property changes.")]
    public event EventHandler? DisabledForeColorChanged;

    /// <summary>Occurs when the <see cref="BorderThickness" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the BorderThickness property changes.")]
    public event EventHandler? BorderThicknessChanged;

    /// <summary>Occurs when the <see cref="BorderStyle" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the BorderStyle property changes.")]
    public event EventHandler? BorderStyleChanged;

    /// <summary>Occurs when the Line is drawing.</summary>
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("Occurs when the Line is drawing.")]
    public event EventHandler<LinePenEventArgs>? LineDrawing;

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnPaint(e);
            return;
        }

        using var borderPen = new Pen(BorderColor, BorderThickness);
        borderPen.DashStyle = BorderStyle;
        OnLineDrawing(new LinePenEventArgs(borderPen));

        var g = e.Graphics;
        g.Clear(BackColor);

        // nadpis a medzera v ramiku ako GroupBox vo Windows: text od 6 px (TextRenderer pridava okraj), ciara prerusena
        // od 8 px po koniec textu
        var caption = Rectangle.Empty;
        if (!string.IsNullOrEmpty(Text))
        {
            var textSize = TextRenderer.MeasureText(g, Text, Font);
            TextRenderer.DrawText(g, Text, Font, new Point(LogicalToDeviceUnits(CaptionTextX), 0), Enabled ? ForeColor : DisabledForeColor);
            caption = new Rectangle(LogicalToDeviceUnits(CaptionGapX), 0, Math.Max(0, textSize.Width - 3), textSize.Height);
        }

        var top = Font.Height / 2;
        ExRenderer.For(Look).DrawGroupBox(g, new Rectangle(0, top, Width, Height - top), caption, borderPen);
    }

    /// <summary>Raises the <see cref="BorderColorChanged" /> event.</summary>
    protected virtual void OnBorderColorChanged()
    {
        BorderColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="BorderThicknessChanged" /> event.</summary>
    protected virtual void OnBorderThicknessChanged()
    {
        BorderThicknessChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="BorderStyleChanged" /> event.</summary>
    protected virtual void OnBorderStyleChanged()
    {
        BorderStyleChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="LineDrawing" /> event.</summary>
    /// <param name="e">A <see cref="LinePenEventArgs" /> with the pen used to draw the line.</param>
    protected virtual void OnLineDrawing(LinePenEventArgs e)
    {
        LineDrawing?.Invoke(this, e);
    }

    /// <summary>Raises the <see cref="DisabledForeColor" /> event.</summary>
    protected virtual void OnDisabledForeColorChanged()
    {
        DisabledForeColorChanged?.Invoke(this, EventArgs.Empty);
    }
}
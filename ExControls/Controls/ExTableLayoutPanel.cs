using ExControls.Controls;
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace ExControls;

/// <summary>
/// Extended TableLayoutPanel control: in the custom style it draws the cell borders with its own color and thickness.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(TableLayoutPanel), "TableLayoutPanel.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExTableLayoutPanel.ico")]
#endif
public class ExTableLayoutPanel : TableLayoutPanel, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.KeepDefaults(this, theme, nameof(CellBorderStyle), nameof(BorderColor));
        ExThemer.Apply(Controls, theme);
        BackColor = theme.PanelBackColor;
        ForeColor = theme.PanelForeColor;
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        if (!IsSystemLook && CellBorderStyle == TableLayoutPanelCellBorderStyle.Single)
        {
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            BorderColor = theme.BorderColor;
        }
    }

    private Color _borderColor;
    private int _borderThickness;
    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExTableLayoutPanel" /> class in the default style.
    /// </summary>
    public ExTableLayoutPanel()
    {
        _borderColor = Color.Empty;
        _borderThickness = 1;
    }

    /// <summary>
    /// Color of the TableLayoutPanel's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Empty")]
    [ExDescription("Color of the TableLayoutPanel's border.")]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (value == _borderColor)
                return;

            _borderColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Thickness of the TableLayoutPanel's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(1)]
    [ExDescription("Thickness of the TableLayoutPanel's border.")]
    public int BorderThickness
    {
        get => _borderThickness;
        set
        {
            if (value == _borderThickness)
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

    /// <summary>Receives a call when the cell should be refreshed.</summary>
    /// <param name="e">A <see cref="System.Windows.Forms.TableLayoutCellPaintEventArgs" /> that provides data for the event.</param>
    protected override void OnCellPaint(TableLayoutCellPaintEventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnCellPaint(e);
            return;
        }

        var r = e.CellBounds;
        using var pen = new Pen(BorderColor, BorderThickness);
        // top and left lines
        e.Graphics.DrawLine(pen, r.X, r.Y, r.X + r.Width, r.Y);
        e.Graphics.DrawLine(pen, r.X, r.Y, r.X, r.Y + r.Height);
        // last row? move hor.lines 1 up!
        var cy = e.Row == RowCount - 1 ? -1 : 0;
        if (cy != 0)
            e.Graphics.DrawLine(pen, r.X, r.Y + r.Height + cy,
                r.X + r.Width, r.Y + r.Height + cy);
        // last column ? move vert. lines 1 left!
        var cx = e.Column == ColumnCount - 1 ? -1 : 0;
        if (cx != 0)
            e.Graphics.DrawLine(pen, r.X + r.Width + cx, r.Y,
                r.X + r.Width + cx, r.Y + r.Height);
    }
}
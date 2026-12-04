using ExControls.Controls;

namespace ExControls;

/// <summary>
/// Extended ListBox control: in the custom style it draws the border with its own color and thickness, the selected rows in
/// their own background and text colors and a disabled list in its own colors.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(ListBox), "ListBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExListBox.ico")]
#endif
public class ExListBox : ListBox, IExControl, IThemeable
{
    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    // DrawMode z navrhu - vlastny styl kresli polozky sam (OwnerDrawFixed), predvoleny ho vrati
    private DrawMode _drawMode = DrawMode.Normal;
    private Color _selectedRowBackColor;
    private Color _selectedRowForeColor;
    private Color _borderColor;
    private Color _disabledBackColor;
    private Color _disabledForeColor;
    private Color _disabledBorderColor;
    private int _borderThickness;

    /// <summary>
    /// Switches the list to the custom style and sets its colors by the theme (the box colors also in the system style). A list
    /// designed in the custom style keeps it also in the system style. In the custom style a list with a border gets a 1 px
    /// border, a list without a border stays without one.
    /// </summary>
    /// <param name="theme">theme to apply</param>
    public void ApplyTheme(ExTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        ExThemer.KeepDefaults(this, theme, nameof(Look), nameof(BorderStyle), nameof(SelectedRowBackColor),
            nameof(SelectedRowForeColor), nameof(BorderColor), nameof(DisabledBorderColor), nameof(DisabledBackColor),
            nameof(DisabledForeColor));
        Look = ExThemer.ResolveLook(Look, theme);
        // farby boxu zo schemy platia aj pri systemovom vzhlade prvkov (ako obsluha ListBox v programoch)
        BackColor = theme.BoxBackColor;
        ForeColor = theme.BoxForeColor;
        this.SetDarkScrollBars(theme.DarkScrollBars);
        if (theme.Look == ExLook.System)
            return;

        // Fixed3D ma dvojpixelovy ramik, vlastny styl prekresli len BorderThickness
        if (BorderStyle != BorderStyle.None)
            BorderStyle = BorderStyle.FixedSingle;
        SelectedRowBackColor = theme.HighlightBackColor;
        SelectedRowForeColor = theme.HighlightForeColor;
        BorderColor = theme.BorderColor;
        DisabledBorderColor = theme.BorderColor;
        DisabledBackColor = theme.PanelBackColor;
        DisabledForeColor = ExThemer.DisabledTextColor(theme.BoxForeColor, theme.PanelBackColor);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExListBox" /> class in the default style.
    /// </summary>
    public ExListBox()
    {
        _borderColor = Color.DimGray;
        _borderThickness = 1;
        _disabledBorderColor = SystemColors.InactiveBorder;
        _disabledBackColor = SystemColors.Control;
        _disabledForeColor = SystemColors.GrayText;
        _selectedRowBackColor = SystemColors.Highlight;
        _selectedRowForeColor = SystemColors.HighlightText;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnCreateControl()
    {
        base.OnCreateControl();
        if (!IsSystemLook)
        {
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Opaque, true);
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
                base.DrawMode = IsSystemLook ? _drawMode : DrawMode.OwnerDrawFixed;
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
    /// Gets or sets how the items are drawn in the default style; the custom style always draws them itself
    /// (<see cref="DrawMode.OwnerDrawFixed" />).
    /// </summary>
    [DefaultValue(DrawMode.Normal)]
    public override DrawMode DrawMode
    {
        get => _drawMode;
        set
        {
            _drawMode = value;
            if (IsSystemLook)
                base.DrawMode = value;
        }
    }

    /// <summary>
    /// DrawMode, ktorym zoznam naozaj kresli (vlastny styl OwnerDrawFixed) - pre testy.
    /// </summary>
    internal DrawMode NativeDrawMode => base.DrawMode;

    /// <summary>
    /// Color of the selected row.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Highlight")]
    [ExDescription("Color of the selected row.")]
    public Color SelectedRowBackColor
    {
        get => _selectedRowBackColor;
        set
        {
            if (_selectedRowBackColor == value)
                return;
            _selectedRowBackColor = value;
            Invalidate();
            OnSelectedRowBackColorChanged();
        }
    }

    /// <summary>
    /// Text color of the selected rows; with a light <see cref="SelectedRowBackColor" /> it has to be dark.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "HighlightText")]
    [ExDescription("Text color of the selected rows.")]
    public Color SelectedRowForeColor
    {
        get => _selectedRowForeColor;
        set
        {
            if (_selectedRowForeColor == value)
                return;
            _selectedRowForeColor = value;
            Invalidate();
            OnSelectedRowForeColorChanged();
        }
    }

    /// <summary>
    /// Color of the ListBox's border.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "DimGray")]
    [ExDescription("Color of the ListBox's border.")]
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
    /// Color of the ListBox's border when it is disabled.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "InactiveBorder")]
    [ExDescription("Color of the ListBox's border when it is disabled.")]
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
    /// Background color of the ListBox when it is disabled.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Control")]
    [ExDescription("Background color of the ListBox's when it is disabled.")]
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
    /// Foreground color of the ListBox when it is disabled
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "GrayText")]
    [ExDescription("Foreground color of the ListBox's when it is disabled.")]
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
    /// Width of the ListBox's border.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(1)]
    [ExDescription("Width of the ListBox's border.")]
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

    /// <summary>Occurs when the <see cref="SelectedRowBackColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the SelectedRowBackColor property changes.",true)]
    public event EventHandler? SelectedRowBackColorChanged;

    /// <summary>Raises the <see cref="SelectedRowBackColorChanged" /> event.</summary>
    protected virtual void OnSelectedRowBackColorChanged()
    {
        SelectedRowBackColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Occurs when the <see cref="SelectedRowForeColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the SelectedRowForeColor property changes.", true)]
    public event EventHandler? SelectedRowForeColorChanged;

    /// <summary>Raises the <see cref="SelectedRowForeColorChanged" /> event.</summary>
    protected virtual void OnSelectedRowForeColorChanged()
    {
        SelectedRowForeColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnDrawItem(e);
            return;
        }

        if (e.Index >= 0)
        {
            // e.ForeColor vybraneho riadku je systemova HighlightText - na svetlom SelectedRowBackColor necitatelna;
            // zakazany zoznam vyber neukazuje
            var selected = Enabled && e.State.HasFlag(DrawItemState.Selected);
            var foreColor = !Enabled ? DisabledForeColor : selected ? SelectedRowForeColor : ForeColor;
            var backColor = !Enabled ? DisabledBackColor : selected ? SelectedRowBackColor : BackColor;
            using var background = new SolidBrush(backColor);

            e.Graphics.FillRectangle(background, e.Bounds);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), e.Font, e.Bounds.Location, foreColor);
        }

        e.DrawFocusRectangle();

        base.OnDrawItem(e);
    }

    /// <inheritdoc />
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        // zoznam bez okraja nema neklientsku oblast - ramik by prekryl okraj obsahu
        if (!IsSystemLook && BorderStyle != BorderStyle.None && m.GetMsg() == Win32.WM.NCPAINT)
            DrawBorder();
        else if (!IsSystemLook && !Enabled && m.GetMsg() == Win32.WM.PAINT)
            FillDisabledBackground();
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Invalidate();
    }

    // zoznam kresli plochu bez poloziek farbou BackColor - zakazany ju vo vlastnom style prekryje DisabledBackColor
    private void FillDisabledBackground()
    {
        var client = ClientRectangle;
        using var empty = new Region(client);
        for (var i = Math.Max(TopIndex, 0); i < Items.Count; i++)
        {
            var item = GetItemRectangle(i);
            if (item.IntersectsWith(client))
                empty.Exclude(item);
            else if (!MultiColumn && item.Top >= client.Bottom)
                break;
        }

        using var graphics = Graphics.FromHwnd(Handle);
        using var brush = new SolidBrush(DisabledBackColor);
        graphics.FillRegion(brush, empty);
    }

    // ram do neklientskej oblasti okna prvku (zoznam nezvyraznuje ram pod mysou ani s fokusom)
    private void DrawBorder()
    {
        var state = Enabled ? ExControlState.Normal : ExControlState.Disabled;
        var colors = new BoxColors(BorderColor, BorderColor, DisabledBorderColor);
        ExRenderer.PaintNonClient(this, (g, bounds) => ExRenderer.For(Look).DrawBoxFrame(g, bounds, BorderThickness, state, colors));
    }
}
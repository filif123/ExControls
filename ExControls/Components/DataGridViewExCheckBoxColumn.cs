namespace ExControls;

/// <summary>
/// DataGridView column of <see cref="DataGridViewExCheckBoxCell" /> cells, which can be drawn in the custom style like
/// <see cref="ExCheckBox" />.
/// </summary>
public class DataGridViewExCheckBoxColumn : DataGridViewCheckBoxColumn, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.KeepDefaults(this, theme, nameof(BorderColor), nameof(MarkColor), nameof(SquareBackColor), nameof(HighlightColor),
            nameof(AccentColor), nameof(AccentForeColor));
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        if (theme.Look == ExLook.System)
            return;

        BorderColor = theme.BorderColor;
        MarkColor = theme.MarkColor;
        SquareBackColor = theme.PanelBackColor;
        HighlightColor = theme.HighlightBackColor;
        AccentColor = theme.AccentColor;
        AccentForeColor = theme.AccentForeColor;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewExCheckBoxColumn" /> class with cells in the default style.
    /// </summary>
    public DataGridViewExCheckBoxColumn()
    {
        CellTemplate = new DataGridViewExCheckBoxCell();
        BorderColor = Color.Black;
        MarkColor = Color.Black;
        SquareBackColor = Color.White;
        HighlightColor = Color.FromArgb(0, 120, 215);
    }

    /// <inheritdoc />
    public sealed override DataGridViewCell? CellTemplate
    {
        get => base.CellTemplate;
        set
        {
            base.CellTemplate = value switch
            {
                null or DataGridViewCheckBoxCell => value,
                _ => throw new InvalidCastException(),
            };
        }
    }

    private DataGridViewExCheckBoxCell DynCheckBoxCellTemplate => (DataGridViewExCheckBoxCell)CellTemplate!;

    /// <summary>
    /// Gets or sets the look of the cells like <see cref="ExCheckBox.Look" />.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(ExLook.System)]
    [Description("Look of the cells: Windows draws them (System) or they draw themselves like Windows 10 or Windows 11 controls.")]
    public ExLook Look
    {
        get => DynCheckBoxCellTemplate.Look;
        set
        {
            if (Look == value)
                return;
            DynCheckBoxCellTemplate.Look = value;
            ForEachCell(cell => cell.Look = value);
        }
    }

    /// <summary>
    /// Gets or sets whether Windows draws the cells of the column. Obsolete: use <see cref="Look" />.
    /// </summary>
    [Obsolete(ExLookCompat.DefaultStyleMessage)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool DefaultStyle
    {
        get => Look == ExLook.System;
        set => Look = ExLookCompat.FromDefaultStyle(value, Look);
    }

    /// <summary>
    /// Color of the CheckBox's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [Description("Color of the CheckBox's border.")]
    public Color BorderColor
    {
        get => DynCheckBoxCellTemplate.BorderColor;
        set
        {
            if (BorderColor == value)
                return;
            DynCheckBoxCellTemplate.BorderColor = value;
            ForEachCell(cell => cell.BorderColor = value);
        }
    }

    /// <summary>
    /// Color of the CheckBox's mark
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [Description("Color of the CheckBox's mark.")]
    public Color MarkColor
    {
        get => DynCheckBoxCellTemplate.MarkColor;
        set
        {
            if (MarkColor == value)
                return;
            DynCheckBoxCellTemplate.MarkColor = value;
            ForEachCell(cell => cell.MarkColor = value);
        }
    }

    /// <summary>
    /// Background color of CheckBox's square
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [Description("Background color of CheckBox's square.")]
    public Color SquareBackColor
    {
        get => DynCheckBoxCellTemplate.SquareBackColor;
        set
        {
            if (SquareBackColor == value)
                return;
            DynCheckBoxCellTemplate.SquareBackColor = value;
            ForEachCell(cell => cell.SquareBackColor = value);
        }
    }

    /// <summary>
    /// Color of the border and mark of CheckBox when mouse is over the Control
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 120, 215")]
    [Description("Color of the border and mark of CheckBox when mouse is over the Control.")]
    public Color HighlightColor
    {
        get => DynCheckBoxCellTemplate.HighlightColor;
        set
        {
            if (HighlightColor == value)
                return;
            DynCheckBoxCellTemplate.HighlightColor = value;
            ForEachCell(cell => cell.HighlightColor = value);
        }
    }

    /// <summary>
    /// Fill of a checked box in the Windows 11 look, border and mark under the mouse in the Windows 10 look (<see cref="Look" />).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 103, 192")]
    [Description("Fill of a checked box in the Windows 11 look, border and mark under the mouse in the Windows 10 look.")]
    public Color AccentColor
    {
        get => DynCheckBoxCellTemplate.AccentColor;
        set
        {
            if (AccentColor == value)
                return;
            DynCheckBoxCellTemplate.AccentColor = value;
            ForEachCell(cell => cell.AccentColor = value);
        }
    }

    /// <summary>
    /// Mark on the accent fill in the Windows 11 look (<see cref="Look" />).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "White")]
    [Description("Mark on the accent fill in the Windows 11 look.")]
    public Color AccentForeColor
    {
        get => DynCheckBoxCellTemplate.AccentForeColor;
        set
        {
            if (AccentForeColor == value)
                return;
            DynCheckBoxCellTemplate.AccentForeColor = value;
            ForEachCell(cell => cell.AccentForeColor = value);
        }
    }

    // nastavenie sablony dostanu aj bunky existujucich riadkov (vratane prveho)
    private void ForEachCell(Action<DataGridViewExCheckBoxCell> action)
    {
        if (DataGridView == null)
            return;
        var rows = DataGridView.Rows;
        for (var i = 0; i < rows.Count; i++)
            if (rows.SharedRow(i).Cells[Index] is DataGridViewExCheckBoxCell cell)
                action(cell);
        DataGridView.InvalidateColumn(Index);
    }
}

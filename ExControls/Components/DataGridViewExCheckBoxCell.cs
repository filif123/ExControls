namespace ExControls;

/// <summary>
/// DataGridView cell with a check box that can be drawn in the custom style with its own colors like <see cref="ExCheckBox" />.
/// </summary>
public class DataGridViewExCheckBoxCell : DataGridViewCheckBoxCell
{
    private bool _hover;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataGridViewExCheckBoxCell" /> class in the default style.
    /// </summary>
    public DataGridViewExCheckBoxCell()
    {
        BorderColor = Color.Black;
        MarkColor = Color.Black;
        SquareBackColor = Color.White;
        HighlightColor = Color.FromArgb(0, 120, 215);
        AccentColor = ExColors.Windows11Accent;
        AccentForeColor = Color.White;
    }

    /// <summary>
    /// Gets or sets the look of the cell like <see cref="ExCheckBox.Look" />.
    /// </summary>
    public ExLook Look
    {
        get;
        set
        {
            field = value;
            DataGridView?.InvalidateColumn(ColumnIndex);
        }
    }

    /// <summary>
    /// Gets or sets whether Windows draws the cell. Obsolete: use <see cref="Look" />.
    /// </summary>
    [Obsolete(ExLookCompat.DefaultStyleMessage)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool DefaultStyle
    {
        get => Look == ExLook.System;
        set => Look = ExLookCompat.FromDefaultStyle(value, Look);
    }

    /// <summary>
    /// Color of the CheckBox's border
    /// </summary>
    public Color BorderColor
    {
        get;
        set
        {
            field = value;
            DataGridView?.InvalidateColumn(ColumnIndex);
        }
    }

    /// <summary>
    /// Color of the CheckBox's mark
    /// </summary>
    public Color MarkColor
    {
        get;
        set
        {
            field = value;
            DataGridView?.InvalidateColumn(ColumnIndex);
        }
    }

    /// <summary>
    /// Background color of CheckBox's square
    /// </summary>
    public Color SquareBackColor
    {
        get;
        set
        {
            field = value;
            DataGridView?.InvalidateColumn(ColumnIndex);
        }
    }

    /// <summary>
    /// Color of the border and mark of CheckBox when mouse is over the Control
    /// </summary>
    public Color HighlightColor
    {
        get;
        set
        {
            field = value;
            DataGridView?.InvalidateColumn(ColumnIndex);
        }
    }

    /// <summary>
    /// Fill of a checked box in the Windows 11 look, border and mark under the mouse in the Windows 10 look (<see cref="Look" />).
    /// </summary>
    public Color AccentColor
    {
        get;
        set
        {
            field = value;
            DataGridView?.InvalidateColumn(ColumnIndex);
        }
    }

    /// <summary>
    /// Mark on the <see cref="AccentColor" /> fill in the Windows 11 look (<see cref="Look" />).
    /// </summary>
    public Color AccentForeColor
    {
        get;
        set
        {
            field = value;
            DataGridView?.InvalidateColumn(ColumnIndex);
        }
    }

    /// <inheritdoc />
    public override object Clone()
    {
        var cell = (DataGridViewExCheckBoxCell)base.Clone();
        cell.Look = Look;
        cell.BorderColor = BorderColor;
        cell.MarkColor = MarkColor;
        cell.SquareBackColor = SquareBackColor;
        cell.HighlightColor = HighlightColor;
        cell.AccentColor = AccentColor;
        cell.AccentForeColor = AccentForeColor;
        return cell;
    }

    /// <inheritdoc />
    protected override void Paint(Graphics graphics,
        Rectangle clipBounds, Rectangle cellBounds,
        int rowIndex, DataGridViewElementStates elementState,
        object? value, object? formattedValue, string? errorText,
        DataGridViewCellStyle cellStyle,
        DataGridViewAdvancedBorderStyle advancedBorderStyle,
        DataGridViewPaintParts paintParts)
    {
        if (Look == ExLook.System)
        {
            base.Paint(graphics, clipBounds, cellBounds, rowIndex, elementState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);
            return;
        }

        // Draw the cell background, if specified.
        if ((paintParts & DataGridViewPaintParts.Background) == DataGridViewPaintParts.Background)
        {
            var selected = (elementState & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;
            using var cellBackground = selected ? new SolidBrush(cellStyle.SelectionBackColor) : new SolidBrush(cellStyle.BackColor);
            graphics.FillRectangle(cellBackground, cellBounds);
        }

        // Draw the cell borders, if specified.
        if ((paintParts & DataGridViewPaintParts.Border) == DataGridViewPaintParts.Border)
            PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);

        var renderer = ExRenderer.For(Look);
        var size = renderer.GetCheckBoxSize((DataGridView?.DeviceDpi ?? 96) / 96f);
        var box = new Rectangle(GetCheckBoxPoint(cellBounds, size), size);
        // bunka len na citanie ma znacku sivu ako zakazany checkbox
        var state = _hover ? ExControlState.Hot
            : elementState == DataGridViewElementStates.ReadOnly ? ExControlState.Disabled
            : ExControlState.Normal;
        var check = formattedValue is true ? CheckState.Checked : CheckState.Unchecked;
        renderer.DrawCheckBox(graphics, box, check, state, new CheckColors(BorderColor, SquareBackColor, MarkColor, HighlightColor, Color.DimGray, AccentColor, AccentForeColor));
    }

    private static Point GetCheckBoxPoint(Rectangle cellBounds, Size size)
    {
        var x = cellBounds.Width / 2 - size.Width / 2;
        var y = cellBounds.Height / 2 - size.Height / 2;

        if (x < 0) x = 0;
        if (y < 0) y = 0;

        return new Point(cellBounds.X + x, cellBounds.Y + y);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(DataGridViewCellMouseEventArgs e)
    {
        if (Look == ExLook.System)
        {
            base.OnMouseMove(e);
            return;
        }

        if (DataGridView == null)
            return;
        var mouseInContentBounds = _hover;
        _hover = GetContentBounds(e.RowIndex).Contains(e.X, e.Y);
        if (mouseInContentBounds != _hover) DataGridView.InvalidateCell(ColumnIndex, e.RowIndex);
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(int rowIndex)
    {
        if (Look == ExLook.System)
        {
            base.OnMouseLeave(rowIndex);
            return;
        }

        if (DataGridView == null)
            return;

        if (_hover)
        {
            _hover = false;
            DataGridView.InvalidateCell(ColumnIndex, rowIndex);
        }
    }
}

namespace ExControls.Tests.Controls;

/// <summary>
/// Bunka comba v tabulke vo vzhlade Windows 11: plocha je plocha tlacidla Windows aj pod textom - text nema pozadie
/// farby stylu (systemova farba tlacidla by pod nim bola sivy pruh).
/// </summary>
[STATestClass]
public class DataGridViewExComboBoxCellTests
{
    [TestMethod]
    public void Paint_Windows11_TextBezPozadiaStylu()
    {
        using var grid = new DataGridView { AllowUserToAddRows = false };
        var column = new DataGridViewExComboBoxColumn { CellTemplate = new PaintingComboCell() };
        grid.Columns.Add(column);
        column.ApplyTheme(new ExTheme { Look = ExLook.Windows11, ButtonBackColor = SystemColors.ButtonFace });
        // riadok az po teme ako v programe - bunka dostane styl stlpca
        grid.Rows.Add();
        var cell = (PaintingComboCell)grid.Rows[0].Cells[0];
        Assert.AreEqual(SystemColors.ButtonFace, cell.StyleNormal.BackColor);

        using var bitmap = new Bitmap(80, 23);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.White);
            cell.PaintAt(g, new Rectangle(0, 0, 80, 23), grid.DefaultCellStyle);
        }

        var gray = SystemColors.ButtonFace.ToArgb();
        var grayPixels = 0;
        for (var y = 0; y < bitmap.Height; y++)
        for (var x = 0; x < bitmap.Width; x++)
            if (bitmap.GetPixel(x, y).ToArgb() == gray)
                grayPixels++;
        Assert.AreEqual(0, grayPixels);
    }

    private sealed class PaintingComboCell : DataGridViewExComboBoxCell
    {
        public void PaintAt(Graphics g, Rectangle bounds, DataGridViewCellStyle style) =>
            Paint(g, bounds, bounds, RowIndex, DataGridViewElementStates.None, "3L", "3L", null, style,
                new DataGridViewAdvancedBorderStyle(), DataGridViewPaintParts.All);
    }
}

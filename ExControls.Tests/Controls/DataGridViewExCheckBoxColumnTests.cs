namespace ExControls.Tests.Controls;

/// <summary>
/// Vlastnosti stlpca DataGridViewExCheckBoxColumn sa prenesu do buniek vsetkych existujucich riadkov vratane prveho.
/// </summary>
[TestClass]
public class DataGridViewExCheckBoxColumnTests
{
    [TestMethod]
    public void TemaPoPridaniRiadkov_VsetkyBunkyVratanePrvehoRiadku_VlastnyVzhlad()
    {
        using var grid = new DataGridView { AllowUserToAddRows = false };
        var column = new DataGridViewExCheckBoxColumn();
        grid.Columns.Add(column);
        grid.Rows.Add(true);
        grid.Rows.Add(false);
        grid.Rows.Add(true);

        column.ApplyTheme(new ExTheme { BorderColor = Color.Red, MarkColor = Color.Green, PanelBackColor = Color.Blue });

        for (var row = 0; row < grid.Rows.Count; row++)
        {
            var cell = (DataGridViewExCheckBoxCell)grid.Rows.SharedRow(row).Cells[column.Index];
            Assert.AreNotEqual(ExLook.System, cell.Look, $"row {row}");
            Assert.AreEqual(Color.Red, cell.BorderColor, $"row {row}");
            Assert.AreEqual(Color.Green, cell.MarkColor, $"row {row}");
            Assert.AreEqual(Color.Blue, cell.SquareBackColor, $"row {row}");
        }
    }
}

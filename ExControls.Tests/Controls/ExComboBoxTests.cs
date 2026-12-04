namespace ExControls.Tests.Controls;

/// <summary>
/// Drop-down list of the combo box in the Windows 10 and Windows 11 looks: the selected row has the highlight colors of the
/// theme (in a light theme white text on blue), the other rows the text color of the box.
/// </summary>
[STATestClass]
public class ExComboBoxTests
{
    [TestMethod]
    public void OnDrawItem_VybranyRiadok_TextFarbouZvyraznenia()
    {
        using var combo = new DrawingComboBox { Look = ExLook.Windows11 };
        combo.Items.Add("Svetla");
        combo.DropDownSelectedRowBackColor = Color.Blue;
        combo.DropDownSelectedRowForeColor = Color.Lime;
        combo.StyleNormal.ForeColor = Color.Black;

        Assert.IsGreaterThan(0, LimePixels(combo, DrawItemState.Selected));
        Assert.AreEqual(0, LimePixels(combo, DrawItemState.None));
    }

    [TestMethod]
    public void ApplyTheme_FarbaTextuVybranehoRiadka_ZTemyASystemovaZNavrhu()
    {
        using var combo = new ExComboBox();

        ExThemer.Apply(combo, new ExTheme { Look = ExLook.Windows11, HighlightForeColor = Color.Yellow });
        Assert.AreEqual(Color.Yellow, combo.DropDownSelectedRowForeColor);

        ExThemer.Apply(combo, new ExTheme { Look = ExLook.System });
        Assert.AreEqual(SystemColors.HighlightText, combo.DropDownSelectedRowForeColor);
    }

    [TestMethod]
    public void ApplyTheme_RozbalenyZoznam_FarbaBoxu()
    {
        using var combo = new ExComboBox();

        // zoznam je biely ako vo Windows, nie farby panela
        ExThemer.Apply(combo, new ExTheme { Look = ExLook.Windows11, BoxBackColor = Color.White, PanelBackColor = Color.Gainsboro });

        Assert.AreEqual(Color.White, combo.DropDownBackColor);
    }

    [TestMethod]
    [DataRow("Segoe UI", 9f, ComboBoxStyle.DropDownList)]
    [DataRow("Segoe UI", 9f, ComboBoxStyle.DropDown)]
    [DataRow("Segoe UI", 8.25f, ComboBoxStyle.DropDownList)]
    [DataRow("Microsoft Sans Serif", 8.25f, ComboBoxStyle.DropDown)]
    [DataRow("Segoe UI", 15.75f, ComboBoxStyle.DropDownList)]
    public void Vyska_VlastnyVzhlad_AkoWindows(string family, float size, ComboBoxStyle style)
    {
        // combo vo vzhlade kresli samo - pole ma aj tak vysku ako combo Windows s rovnakym pismom
        using var font = new Font(family, size);
        using var form = HiddenForm();
        var native = new ComboBox { Font = font, DropDownStyle = style };
        var combo = new ExComboBox { Look = ExLook.Windows11, Font = font, DropDownStyle = style };
        form.Controls.AddRange([native, combo]);
        form.Show();

        Assert.AreEqual(native.Height, combo.Height);
        // polozky zoznamu ostavaju podla ItemHeight
        Assert.AreEqual(font.Height + 2, combo.ItemHeight);
    }

    [TestMethod]
    public void Vyska_PrepnutieVzhladuAPisma_AkoWindows()
    {
        using var small = new Font("Segoe UI", 9f);
        using var large = new Font("Segoe UI", 12f);
        using var form = HiddenForm();
        var native = new ComboBox { Font = small };
        var combo = new ExComboBox { Font = small };
        form.Controls.AddRange([native, combo]);
        form.Show();

        combo.Look = ExLook.Windows10;
        Assert.AreEqual(native.Height, combo.Height);

        native.Font = large;
        combo.Font = large;
        Assert.AreEqual(native.Height, combo.Height);
    }

    private static Form HiddenForm() =>
        new() { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-3000, -3000) };

    private static int LimePixels(DrawingComboBox combo, DrawItemState state)
    {
        using var bitmap = new Bitmap(200, 40);
        using var font = new Font("Segoe UI", 20f, FontStyle.Bold);
        using (var g = Graphics.FromImage(bitmap))
            combo.PaintItem(new DrawItemEventArgs(g, font, new Rectangle(0, 0, 200, 40), 0, state));

        var count = 0;
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.G > 200 && pixel.R < 80 && pixel.B < 80)
                    count++;
            }
        }

        return count;
    }

    private sealed class DrawingComboBox : ExComboBox
    {
        public void PaintItem(DrawItemEventArgs e) => OnDrawItem(e);
    }
}

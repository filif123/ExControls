namespace ExControls.Tests.Controls;

/// <summary>
/// Kreslenie poloziek ExListBox vo vlastnom style: text vybraneho riadku vo farbe SelectedRowForeColor (nie systemovej
/// HighlightText, ktora je na svetlom vybere necitatelna), text zakazaneho zoznamu vo farbe DisabledForeColor.
/// </summary>
[STATestClass]
public class ExListBoxTests
{
    [TestMethod]
    public void VybranyRiadok_TextVoFarbeSelectedRowForeColor()
    {
        using var list = new TestList { Look = ExLook.Windows10, SelectedRowBackColor = Color.White, SelectedRowForeColor = Color.Black };

        using var bitmap = list.DrawFirstItem(DrawItemState.Selected);

        Assert.IsTrue(CountPixels(bitmap, c => c.R < 100 && c.G < 100 && c.B < 100) > 0, "the text is not black");
    }

    [TestMethod]
    public void ZakazanyZoznam_TextVoFarbeDisabledForeColor()
    {
        using var list = new TestList { Look = ExLook.Windows10, BackColor = Color.White, DisabledForeColor = Color.Red, Enabled = false };

        using var bitmap = list.DrawFirstItem(DrawItemState.Disabled);

        Assert.IsTrue(CountPixels(bitmap, c => c.R > 150 && c.G < 100 && c.B < 100) > 0, "the text is not red");
    }

    [TestMethod]
    public void ZakazanyZoznam_PozadieVoFarbeDisabledBackColorBezVyberu()
    {
        using var list = new TestList
        {
            Look = ExLook.Windows10, BackColor = Color.White, SelectedRowBackColor = Color.Blue, DisabledBackColor = Color.Lime,
            Enabled = false
        };

        using var bitmap = list.DrawFirstItem(DrawItemState.Selected | DrawItemState.Disabled);

        Assert.AreEqual(Color.Lime.ToArgb(), bitmap.GetPixel(bitmap.Width - 2, 2).ToArgb());
    }

    private static int CountPixels(Bitmap bitmap, Func<Color, bool> match)
    {
        var count = 0;
        for (var x = 0; x < bitmap.Width; x++)
            for (var y = 0; y < bitmap.Height; y++)
                if (match(bitmap.GetPixel(x, y)))
                    count++;
        return count;
    }

    private sealed class TestList : ExListBox
    {
        public TestList() => Items.Add("Tuesday");

        public Bitmap DrawFirstItem(DrawItemState state)
        {
            var bitmap = new Bitmap(120, 20);
            using var g = Graphics.FromImage(bitmap);
            OnDrawItem(new DrawItemEventArgs(g, Font, new Rectangle(0, 0, 120, 20), 0, state));
            return bitmap;
        }
    }
}

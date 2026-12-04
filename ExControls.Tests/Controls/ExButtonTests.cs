namespace ExControls.Tests.Controls;

/// <summary>
/// ExButton in the Windows 10 look: the button under the mouse gets the border color from ExFlatAppearance, BorderColor keeps
/// the original color and the original border comes back afterwards; the disabled text stays readable.
/// </summary>
[TestClass]
public class ExButtonTests
{
    [TestMethod]
    public void PrechodMysou_OkrajFarbouPodMysouAPoOdchodePovodny()
    {
        using var button = CreateButton();

        button.RaiseMouseEnter();
        Assert.AreEqual(Color.Green.ToArgb(), BorderPixel(button));
        Assert.AreEqual(Color.Red, button.ExFlatAppearance.BorderColor);
        button.RaiseMouseLeave();

        Assert.AreEqual(Color.Red.ToArgb(), BorderPixel(button));
    }

    [TestMethod]
    public void NeaktivneTlacidlo_VlastnyVzhladNaTmavomPozadi_TextJeSvetlejsiAkoPozadie()
    {
        using var button = new ExButton { Look = ExLook.Windows10, Enabled = false, Text = "Odstranit", Size = new Size(120, 30) };
        button.BackColor = Color.FromArgb(45, 45, 48);
        button.ForeColor = Color.FromArgb(241, 241, 241);
        button.ExFlatAppearance.BorderColor = Color.FromArgb(67, 67, 70);

        using var bitmap = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));

        var darkest = 255;
        var brightest = 0;
        for (var x = 3; x < bitmap.Width - 3; x++)
        for (var y = 3; y < bitmap.Height - 3; y++)
        {
            darkest = Math.Min(darkest, bitmap.GetPixel(x, y).R);
            brightest = Math.Max(brightest, bitmap.GetPixel(x, y).R);
        }

        Assert.AreEqual(45, darkest, "text nesmie byt tmavsi ako pozadie");
        Assert.IsGreaterThan(90, brightest, "text musi byt citatelny");
    }

    [TestMethod]
    public void NeaktivnaFarbaTextu_LeziMedziPozadimATextom()
    {
        using var button = new ExButton { BackColor = Color.FromArgb(40, 40, 40), ForeColor = Color.FromArgb(240, 240, 240) };

        Assert.IsGreaterThan(40, (int)button.DisabledForeColor.R);
        Assert.IsLessThan(240, (int)button.DisabledForeColor.R);
    }

    private static TestButton CreateButton()
    {
        var button = new TestButton { Look = ExLook.Windows10, Size = new Size(80, 30) };
        button.ExFlatAppearance.BorderColor = Color.Red;
        button.ExFlatAppearance.MouseOverBorderColor = Color.Green;
        button.ExFlatAppearance.FocusBorderColor = Color.Blue;
        return button;
    }

    // farba v strede laveho okraja tlacidla nakresleneho do bitmapy
    private static int BorderPixel(Control button)
    {
        using var bitmap = new Bitmap(button.Width, button.Height);
        button.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
        return bitmap.GetPixel(0, button.Height / 2).ToArgb();
    }

    private sealed class TestButton : ExButton
    {
        public void RaiseMouseEnter() => OnMouseEnter(EventArgs.Empty);

        public void RaiseMouseLeave() => OnMouseLeave(EventArgs.Empty);
    }
}

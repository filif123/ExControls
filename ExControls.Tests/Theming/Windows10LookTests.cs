namespace ExControls.Tests.Theming;

/// <summary>
/// Windows 10 look: square controls whose hover, pressed, focused and default states come from the accent color like in
/// Windows 10, the check box has the size of Windows 10 and the colors of ExFlatAppearance override the computed ones.
/// </summary>
[STATestClass]
public class Windows10LookTests
{
    private static readonly Color Accent = Color.FromArgb(0, 120, 215);
    private static readonly ButtonColors Colors = new(Color.White, Color.Gray, Accent, Color.FromArgb(240, 240, 240));

    [TestMethod]
    public void GetCheckBoxSize_Windows10_13BodovPodlaDpi()
    {
        Assert.AreEqual(new Size(13, 13), ExRenderer.Windows10.GetCheckBoxSize(1f));
        Assert.AreEqual(new Size(20, 20), ExRenderer.Windows10.GetRadioButtonSize(1.5f));
    }

    [TestMethod]
    public void GetButtonFill_StavyTlacidla_AkoWindows10()
    {
        var renderer = ExRenderer.Windows10;

        // na bielom tlacidle su vypne pod mysou a stlaceneho tie z Windows 10 (E5F1FB, CCE4F7)
        Assert.AreEqual(Color.White.ToArgb(), renderer.GetButtonFill(ExControlState.Normal, Colors).ToArgb());
        AssertNear(Color.FromArgb(229, 241, 251), renderer.GetButtonFill(ExControlState.Hot, Colors));
        AssertNear(Color.FromArgb(204, 228, 247), renderer.GetButtonFill(ExControlState.Pressed | ExControlState.Hot, Colors));
        Assert.IsLessThan(255, renderer.GetButtonFill(ExControlState.Disabled, Colors).R);
    }

    [TestMethod]
    public void GetButtonFill_PrepisanieStavu_MaPrednost()
    {
        var colors = Colors with { HotBack = Color.Yellow, PressedBack = Color.Lime };

        Assert.AreEqual(Color.Yellow, ExRenderer.Windows10.GetButtonFill(ExControlState.Hot, colors));
        Assert.AreEqual(Color.Lime, ExRenderer.Windows10.GetButtonFill(ExControlState.Pressed | ExControlState.Hot, colors));
    }

    [TestMethod]
    public void DrawButtonFrame_StavyTlacidla_FarbaAHrubkaOkraja()
    {
        var colors = Colors with { Border = Color.Red, HotBorder = Color.Green, FocusBorder = Color.Blue };

        Assert.AreEqual(Color.Red.ToArgb(), FramePixel(ExControlState.Normal, colors, 0));
        Assert.AreEqual(Color.Blue.ToArgb(), FramePixel(ExControlState.Focused, colors, 0));
        Assert.AreEqual(Color.Green.ToArgb(), FramePixel(ExControlState.Focused | ExControlState.Hot, colors, 0));
        Assert.AreEqual(Color.White.ToArgb(), FramePixel(ExControlState.Normal, colors, 1));

        // predvolene tlacidlo ma okraj v akcente o 1 px hrubsi, BorderSize 0 okraj nekresli
        Assert.AreEqual(Accent.ToArgb(), FramePixel(ExControlState.Default, colors, 1));
        Assert.AreEqual(Color.White.ToArgb(), FramePixel(ExControlState.Normal, colors with { BorderSize = 0 }, 0));
    }

    [TestMethod]
    public void DrawCheckBox_PodMysou_OkrajVAkcente()
    {
        var colors = new CheckColors(Color.Gray, Color.White, Color.Black, Color.Empty, Color.Silver, Accent, Color.White);
        using var bitmap = new Bitmap(13, 13);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.White);
            ExRenderer.Windows10.DrawCheckBox(g, new Rectangle(0, 0, 13, 13), CheckState.Unchecked, ExControlState.Hot, colors);
        }

        Assert.AreEqual(Accent.ToArgb(), bitmap.GetPixel(0, 6).ToArgb());
        Assert.AreEqual(Color.White.ToArgb(), bitmap.GetPixel(6, 6).ToArgb());
    }

    // farba x-teho stlpca v strede vysky tlacidla 40x20 nakresleneho na bielom pozadi
    private static int FramePixel(ExControlState state, ButtonColors colors, int x)
    {
        using var bitmap = new Bitmap(40, 20);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.White);
            ExRenderer.Windows10.DrawButtonFrame(g, new Rectangle(0, 0, 40, 20), state, colors, 1f);
        }

        return bitmap.GetPixel(x, 10).ToArgb();
    }

    private static void AssertNear(Color expected, Color actual)
    {
        Assert.IsLessThanOrEqualTo(2, Math.Abs(expected.R - actual.R), $"{expected} ~ {actual}");
        Assert.IsLessThanOrEqualTo(2, Math.Abs(expected.G - actual.G), $"{expected} ~ {actual}");
        Assert.IsLessThanOrEqualTo(2, Math.Abs(expected.B - actual.B), $"{expected} ~ {actual}");
    }
}

namespace ExControls.Tests.Theming;

/// <summary>
/// Button face of the looks: a system button color means the face of the Windows version (gray E1E1E1 in Windows 10, almost
/// white FDFDFD in Windows 11), states of the native Windows 10 button are tinted from white, other colors stay; a combo box
/// to pick from is a button, an editable one keeps the box color.
/// </summary>
[STATestClass]
public class ButtonFaceTests
{
    private static readonly Color Windows10Face = Color.FromArgb(225, 225, 225);
    private static readonly Color Windows11Face = Color.FromArgb(253, 253, 253);

    [TestMethod]
    public void Face_SystemovaFarbaTlacidla_PlochaVerzieWindows()
    {
        Assert.AreEqual(Windows10Face.ToArgb(), ExRenderer.Windows10.Face(SystemColors.Control).ToArgb());
        Assert.AreEqual(Windows10Face.ToArgb(), ExRenderer.Windows10.Face(SystemColors.ButtonFace).ToArgb());
        Assert.AreEqual(Windows11Face.ToArgb(), ExRenderer.Windows11.Face(SystemColors.Control).ToArgb());

        // rovnaka farba zadana hodnotou alebo ina systemova farba ostava
        var gray = Color.FromArgb(SystemColors.Control.ToArgb());
        Assert.AreEqual(gray, ExRenderer.Windows11.Face(gray));
        Assert.AreEqual(SystemColors.Window, ExRenderer.Windows10.Face(SystemColors.Window));
    }

    [TestMethod]
    public void GetButtonFill_NativneTlacidloWindows10_StavyAkoVoWindows()
    {
        var colors = new ButtonColors(SystemColors.Control, Color.Gray, Color.FromArgb(0, 120, 215), SystemColors.Control);

        // Windows 10 ma tlacidlo pod mysou E5F1FB a stlacene CCE4F7 - nadych akcentu na bielej
        AssertNear(Color.FromArgb(229, 241, 251), ExRenderer.Windows10.GetButtonFill(ExControlState.Hot, colors));
        AssertNear(Color.FromArgb(204, 228, 247), ExRenderer.Windows10.GetButtonFill(ExControlState.Hot | ExControlState.Pressed, colors));
        Assert.AreEqual(Windows10Face.ToArgb(), ExRenderer.Windows10.GetButtonFill(ExControlState.Normal, colors).ToArgb());
    }

    private static void AssertNear(Color expected, Color actual)
    {
        var near = Math.Abs(expected.R - actual.R) <= 2 && Math.Abs(expected.G - actual.G) <= 2 && Math.Abs(expected.B - actual.B) <= 2;
        Assert.IsTrue(near, $"{expected} != {actual}");
    }

    [TestMethod]
    [DataRow(ExLook.Windows10, 225)]
    [DataRow(ExLook.Windows11, 253)]
    public void ExButton_SystemovaFarba_KresliPlochuVzhladu(ExLook look, int face)
    {
        using var button = new ExButton { Look = look, BackColor = SystemColors.Control, Size = new Size(80, 26) };
        using var bitmap = new Bitmap(button.Width, button.Height);

        button.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));

        Assert.AreEqual(Color.FromArgb(face, face, face).ToArgb(), bitmap.GetPixel(6, button.Height / 2).ToArgb());
        // vlastnost ostava systemova farba z navrhu
        Assert.AreEqual(SystemColors.Control, button.BackColor);
    }

    [TestMethod]
    public void ExButton_VlastnaFarba_PlochaBezZmeny()
    {
        using var button = new ExButton { Look = ExLook.Windows11, BackColor = Color.FromArgb(51, 51, 55), Size = new Size(80, 26) };
        using var bitmap = new Bitmap(button.Width, button.Height);

        button.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));

        Assert.AreEqual(Color.FromArgb(51, 51, 55).ToArgb(), bitmap.GetPixel(6, button.Height / 2).ToArgb());
    }

    [TestMethod]
    [DataRow(ExLook.Windows10, 225)]
    [DataRow(ExLook.Windows11, 253)]
    public void DrawComboBox_NaVyber_PlochaTlacidla_NaPisanie_PozadiePola(ExLook look, int face)
    {
        var renderer = ExRenderer.For(look);
        var colors = new ComboColors(Color.White, Color.Gray, Color.Black, SystemColors.Control, Color.Gray, false,
            Color.FromArgb(0, 103, 192), SystemColors.Control);
        using var bitmap = new Bitmap(120, 23);
        using var g = Graphics.FromImage(bitmap);
        var bounds = new Rectangle(0, 0, 120, 23);
        var button = new Rectangle(100, 0, 20, 23);

        renderer.DrawComboBox(g, bounds, button, ExControlState.Normal, false, colors);
        Assert.AreEqual(Color.FromArgb(face, face, face).ToArgb(), bitmap.GetPixel(20, 11).ToArgb(), look.ToString());

        renderer.DrawComboBox(g, bounds, button, ExControlState.Normal, true, colors);
        Assert.AreEqual(Color.White.ToArgb(), bitmap.GetPixel(20, 11).ToArgb(), look.ToString());
    }

    [TestMethod]
    public void ExComboBox_Tema_PlochaTlacidlaAZakazanyTextCitatelny()
    {
        var dark = new ExTheme
        {
            Look = ExLook.Windows11, BoxBackColor = Color.FromArgb(37, 37, 38), BoxForeColor = Color.White,
            ButtonBackColor = Color.FromArgb(51, 51, 55), BorderColor = Color.FromArgb(62, 62, 66)
        };
        using var combo = new ExComboBox();

        ExThemer.Apply(combo, dark);

        Assert.AreEqual(dark.ButtonBackColor, combo.StyleNormal.ButtonBackColor);
        // zakazany text ma proti polu aspon kontrast 3:1 (farba okraja by na nom zmizla)
        Assert.IsGreaterThanOrEqualTo(3.0, ExColors.Contrast(combo.DisabledForeColor, dark.BoxBackColor));

        // systemovy vzhlad vrati farbu z navrhu
        ExThemer.Apply(combo, new ExTheme { Look = ExLook.System });
        Assert.IsNull(combo.StyleNormal.ButtonBackColor);
    }
}

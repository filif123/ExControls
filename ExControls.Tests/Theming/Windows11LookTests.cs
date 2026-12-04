namespace ExControls.Tests.Theming;

/// <summary>
/// Windows 11 look: states of the button come from the accent color, the accent color comes from the theme and the system
/// theme returns the designed one, the check box has the size of Windows 11 and message box buttons take the look.
/// </summary>
[STATestClass]
public class Windows11LookTests
{
    private static readonly ButtonColors Colors = new(Color.White, Color.Gray, Color.FromArgb(0, 103, 192), Color.FromArgb(240, 240, 240));

    [TestMethod]
    public void GetButtonFill_StavyTlacidla_PodlaAkcentu()
    {
        var renderer = ExRenderer.Windows11;

        var normal = renderer.GetButtonFill(ExControlState.Normal, Colors);
        var hot = renderer.GetButtonFill(ExControlState.Hot, Colors);
        var pressed = renderer.GetButtonFill(ExControlState.Pressed | ExControlState.Hot, Colors);
        var disabled = renderer.GetButtonFill(ExControlState.Disabled, Colors);

        Assert.AreEqual(Color.White.ToArgb(), normal.ToArgb());
        // pod mysou a stlacene je vypln blizsie k akcentu (modra zlozka vyssia ako cervena)
        Assert.IsGreaterThan(hot.R, hot.B);
        Assert.IsLessThan(hot.R, pressed.R);
        Assert.IsLessThan(255, disabled.R);
    }

    [TestMethod]
    public void GetCheckBoxSize_Windows11_13BodovPodlaDpi()
    {
        Assert.AreEqual(new Size(13, 13), ExRenderer.Windows11.GetCheckBoxSize(1f));
        Assert.AreEqual(new Size(20, 20), ExRenderer.Windows11.GetCheckBoxSize(1.5f));
    }

    [TestMethod]
    public void ExButton_Vzhlady_HoverZAkcentuBezOkrajaAPrepisanieZExFlatAppearance()
    {
        using var button = new ExButton { BackColor = Color.White, AccentColor = Color.Red };
        button.ExFlatAppearance.BorderSize = 2;
        var flat = ((Button)button).FlatAppearance;

        foreach (var look in new[] { ExLook.Windows11, ExLook.Windows10 })
        {
            button.ExFlatAppearance.MouseOverBackColor = Color.Empty;
            button.Look = look;

            // okraj kresli renderer, vypln pod mysou ma nadych akcentu
            Assert.AreEqual(0, flat.BorderSize, look.ToString());
            Assert.IsLessThan(flat.MouseOverBackColor.R, flat.MouseOverBackColor.G, look.ToString());

            // farba z ExFlatAppearance prepise vypocitanu
            button.ExFlatAppearance.MouseOverBackColor = Color.Yellow;
            Assert.AreEqual(Color.Yellow, flat.MouseOverBackColor, look.ToString());
        }

        // system kresli Windows s okrajom a farbami z ExFlatAppearance
        button.Look = ExLook.System;
        Assert.AreEqual(2, flat.BorderSize);
        Assert.AreEqual(Color.Yellow, flat.MouseOverBackColor);
    }

    [TestMethod]
    public void ApplyTheme_AkcentTemy_PrevezmuPrvkyASystemovaTemaVratiNavrhnuty()
    {
        using var button = new ExButton();
        using var check = new ExCheckBox();
        using var box = new ExTextBox();
        var designed = check.AccentColor;

        foreach (Control control in new Control[] { button, check, box })
            ExThemer.Apply(control, new ExTheme { Look = ExLook.Windows11, AccentColor = Color.Orange });
        Assert.AreEqual(Color.Orange, button.AccentColor);
        Assert.AreEqual(Color.Orange, check.AccentColor);
        Assert.AreEqual(Color.Orange, box.AccentColor);

        ExThemer.Apply(check, new ExTheme { Look = ExLook.System });
        Assert.AreEqual(designed, check.AccentColor);
    }

    [TestMethod]
    public void ExMessageBoxForm_StylWindows11_TlacidlaPrevezmuVzhladAAkcent()
    {
        var style = new ExMessageBoxStyle { Look = ExLook.Windows11, AccentColor = Color.Orange, ButtonBackColor = Color.Black };
        using var form = new ExMessageBoxForm(style);

        Assert.AreEqual(ExLook.Windows11, form.bOK.Look);
        Assert.AreEqual(Color.Orange, form.bYes.AccentColor);
        Assert.AreEqual(Color.Black, form.bCancel.BackColor);
    }

    [TestMethod]
    public void ExMessageBoxForm_BezVzhladu_TlacidlaKresliWindows()
    {
        using var form = new ExMessageBoxForm(new ExMessageBoxStyle());

        Assert.AreEqual(ExLook.System, form.bOK.Look);
        Assert.AreEqual(FlatStyle.Standard, form.bOK.FlatStyle);
    }

    [TestMethod]
    public void DrawButtonFrame_HorneADolneRohy_RovnakoZaoblene()
    {
        // tmave tlacidlo na bielom: bod v rohu je tym svetlejsi, cim menej ho pokryva tvar tlacidla
        var colors = new ButtonColors(Color.Black, Color.FromArgb(60, 60, 60), Color.FromArgb(0, 103, 192), Color.White);
        using var bitmap = new Bitmap(80, 26);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.Black);
            ExRenderer.Windows11.DrawButtonFrame(g, new Rectangle(0, 0, 80, 26), ExControlState.Normal, colors, 1f);
        }

        for (var y = 0; y < 6; y++)
        {
            for (var x = 0; x < 6; x++)
            {
                var top = bitmap.GetPixel(x, y).R;
                var bottom = bitmap.GetPixel(x, bitmap.Height - 1 - y).R;
                var right = bitmap.GetPixel(bitmap.Width - 1 - x, y).R;
                // vyhladzovanie GDI+ nie je presne zrkadlove - rozdiel do 64 z 255 (hranaty dolny roh mal az 255)
                Assert.IsLessThanOrEqualTo(64, Math.Abs(top - bottom), $"bod {x},{y}: hore {top}, dole {bottom}");
                Assert.IsLessThanOrEqualTo(64, Math.Abs(top - right), $"bod {x},{y}: vlavo {top}, vpravo {right}");
            }
        }
    }

    [TestMethod]
    public void DrawEditFrame_Windows10_TmavaTema_BokyViditelne_SvetlaOkrajZTemy()
    {
        var renderer = ExRenderer.Windows10;
        var dark = new BoxColors(Color.FromArgb(62, 62, 66), Color.Empty, Color.Empty, Color.FromArgb(37, 37, 38), Color.White);
        var light = dark with { Border = Color.FromArgb(171, 173, 179), Back = Color.White, Fore = Color.Black };
        using var bitmap = new Bitmap(100, 23);
        using var g = Graphics.FromImage(bitmap);

        renderer.DrawEditFrame(g, new Rectangle(0, 0, 100, 23), 1, ExControlState.Normal, dark);
        // okraj farby temy by na poli zmizol (kontrast 1,4) - posunie sa k textu
        Assert.IsGreaterThanOrEqualTo(2.0, ExColors.Contrast(bitmap.GetPixel(0, 11), dark.Back));

        renderer.DrawEditFrame(g, new Rectangle(0, 0, 100, 23), 1, ExControlState.Normal, light);
        Assert.AreEqual(light.Border.ToArgb(), bitmap.GetPixel(0, 11).ToArgb());
    }

    [TestMethod]
    public void DrawEditFrame_Windows11_AkoWindows_BokySlabeSpodnaCiaraTmava()
    {
        // ram z temy sa nepouzije - tahy su z farby textu na pozadi pola
        var light = new BoxColors(Color.FromArgb(171, 173, 179), Color.Empty, Color.Empty, Color.White, Color.Black);
        using var bitmap = new Bitmap(100, 23);
        using var g = Graphics.FromImage(bitmap);

        ExRenderer.Windows11.DrawEditFrame(g, new Rectangle(0, 0, 100, 23), 1, ExControlState.Normal, light);

        // namerane na poli, ktore kresli Windows 11
        Assert.AreEqual(Color.FromArgb(236, 236, 236).ToArgb(), bitmap.GetPixel(0, 11).ToArgb());
        Assert.AreEqual(Color.FromArgb(236, 236, 236).ToArgb(), bitmap.GetPixel(50, 0).ToArgb());
        Assert.AreEqual(Color.FromArgb(236, 236, 236).ToArgb(), bitmap.GetPixel(99, 11).ToArgb());
        Assert.AreEqual(Color.FromArgb(131, 131, 131).ToArgb(), bitmap.GetPixel(50, 22).ToArgb());

        // tmave pole: boky len o malo svetlejsie nez pole, spodna ciara zretelna
        var dark = light with { Border = Color.FromArgb(62, 62, 66), Back = Color.FromArgb(37, 37, 38), Fore = Color.White };
        ExRenderer.Windows11.DrawEditFrame(g, new Rectangle(0, 0, 100, 23), 1, ExControlState.Normal, dark);
        Assert.IsLessThan(1.5, ExColors.Contrast(bitmap.GetPixel(0, 11), dark.Back));
        Assert.IsGreaterThanOrEqualTo(3.0, ExColors.Contrast(bitmap.GetPixel(50, 22), dark.Back));
    }

    [TestMethod]
    public void DrawEditFrame_Windows11_ZakazanePole_SlabyRamASvetlejsiaVnutornaCiara()
    {
        var colors = new BoxColors(Color.FromArgb(171, 173, 179), Color.Empty, Color.Empty, Color.FromArgb(240, 240, 240), Color.Black);
        using var bitmap = new Bitmap(100, 23);
        using var g = Graphics.FromImage(bitmap);

        ExRenderer.Windows11.DrawEditFrame(g, new Rectangle(0, 0, 100, 23), 1, ExControlState.Disabled, colors);
        ExRenderer.Windows11.DrawEditInnerFrame(g, new Rectangle(1, 1, 98, 21), ExControlState.Disabled, colors);

        // namerane na zakazanom poli Windows 11: ram ECECEC aj dole, pod nim FBFBFB
        Assert.AreEqual(Color.FromArgb(236, 236, 236).ToArgb(), bitmap.GetPixel(0, 11).ToArgb());
        Assert.AreEqual(Color.FromArgb(236, 236, 236).ToArgb(), bitmap.GetPixel(50, 22).ToArgb());
        Assert.AreEqual(Color.FromArgb(251, 251, 251).ToArgb(), bitmap.GetPixel(1, 11).ToArgb());
        Assert.AreEqual(Color.FromArgb(251, 251, 251).ToArgb(), bitmap.GetPixel(50, 21).ToArgb());
    }

    [TestMethod]
    [DataRow(20)]
    [DataRow(21)]
    public void SplitSpin_Windows11_TlacidlaRovnakoVysoke(int height)
    {
        var (up, down) = ExRenderer.Windows11.SplitSpin(new Rectangle(0, 0, 16, height));

        Assert.AreEqual(up.Height, down.Height);
        Assert.AreEqual(up.Bottom, down.Top);
        Assert.IsLessThanOrEqualTo(height, down.Bottom);
    }

    [TestMethod]
    public void DrawFieldFrame_Windows11ZaobleneRohy_Windows10Hranate()
    {
        var bounds = new Rectangle(0, 0, 80, 23);
        using var bitmap = new Bitmap(80, 23);
        using var g = Graphics.FromImage(bitmap);
        g.Clear(Color.White);

        ExRenderer.Windows11.DrawFieldFrame(g, bounds, Color.Red, Color.Black, 1f);
        // rohy su pozadie rodica, hrany ram, vnutro bez zmeny
        Assert.AreEqual(Color.Red.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
        Assert.AreEqual(Color.Red.ToArgb(), bitmap.GetPixel(79, 22).ToArgb());
        Assert.AreEqual(Color.Black.ToArgb(), bitmap.GetPixel(40, 0).ToArgb());
        Assert.AreEqual(Color.Black.ToArgb(), bitmap.GetPixel(40, 22).ToArgb());
        Assert.AreEqual(Color.White.ToArgb(), bitmap.GetPixel(40, 11).ToArgb());

        ExRenderer.Windows10.DrawFieldFrame(g, bounds, Color.Red, Color.Black, 1f);
        Assert.AreEqual(Color.Black.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
    }

    [TestMethod]
    public void DrawPickerField_Windows11_ZaobleneRohyPrekryjuTlacidla()
    {
        var bounds = new Rectangle(0, 0, 120, 23);
        var colors = new ComboColors(Color.White, Color.Gray, Color.Black, Color.White, Color.Gray, false, Color.FromArgb(0, 103, 192), Color.Red);
        using var bitmap = new Bitmap(120, 23);
        using var g = Graphics.FromImage(bitmap);

        // tlacidla cez celu vysku pola vo vnutri ramu
        void Buttons()
        {
            using var brush = new SolidBrush(Color.Lime);
            g.FillRectangle(brush, 86, 1, 33, 21);
        }

        ExRenderer.Windows11.DrawPickerField(g, bounds, new Rectangle(86, 1, 33, 21), ExControlState.Normal, colors, Buttons);
        Assert.AreNotEqual(Color.Lime.ToArgb(), bitmap.GetPixel(118, 1).ToArgb());
        Assert.AreEqual(Color.Lime.ToArgb(), bitmap.GetPixel(100, 11).ToArgb());

        // hranate pole Windows 10 tlacidla neprekryje
        ExRenderer.Windows10.DrawPickerField(g, bounds, new Rectangle(86, 1, 33, 21), ExControlState.Normal, colors, Buttons);
        Assert.AreEqual(Color.Lime.ToArgb(), bitmap.GetPixel(118, 1).ToArgb());
    }

    [TestMethod]
    public void DrawComboBox_Windows11_NaPisanie_RamAkoWindows()
    {
        // Windows: ram pola na pisanie a DateTimePickera na bielom poli s ciernym textom 8D8D8D, ram z temy nepouzije
        var bounds = new Rectangle(0, 0, 120, 23);
        var colors = new ComboColors(Color.White, Color.Lime, Color.Black, Color.White, Color.Lime, false, Color.FromArgb(0, 103, 192), Color.White);
        using var bitmap = new Bitmap(120, 23);
        using var g = Graphics.FromImage(bitmap);

        ExRenderer.Windows11.DrawComboBox(g, bounds, new Rectangle(97, 1, 22, 21), ExControlState.Normal, true, colors);
        Assert.AreEqual(Color.FromArgb(141, 141, 141).ToArgb(), bitmap.GetPixel(50, 0).ToArgb());
        Assert.AreEqual(Color.FromArgb(141, 141, 141).ToArgb(), bitmap.GetPixel(50, 22).ToArgb());

        g.Clear(Color.White);
        ExRenderer.Windows11.DrawPickerField(g, bounds, new Rectangle(86, 1, 33, 21), ExControlState.Normal, colors, () => { });
        Assert.AreEqual(Color.FromArgb(141, 141, 141).ToArgb(), bitmap.GetPixel(50, 0).ToArgb());
    }
}

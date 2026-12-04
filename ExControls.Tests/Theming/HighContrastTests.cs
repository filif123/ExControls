using Microsoft.Win32;

namespace ExControls.Tests.Theming;

/// <summary>
/// Windows contrast themes (issue #3): while one is on, ExThemer applies the contrast theme with the system look and colors
/// instead of the application theme, turning it on or off applies the themes again, and the application can opt out.
/// </summary>
[STATestClass]
public class HighContrastTests
{
    private static readonly ExTheme Dark = new()
    {
        Look = ExLook.Windows11, PanelBackColor = Color.FromArgb(30, 30, 30), PanelForeColor = Color.White,
        BoxBackColor = Color.Black, BoxForeColor = Color.White, ButtonBackColor = Color.FromArgb(60, 60, 60),
        BorderColor = Color.Gray, DarkScrollBars = true, TodayText = "Dnes:"
    };

    [TestInitialize]
    public void VypnutyKontrast() => SetHighContrast(false);

    [TestCleanup]
    public void PodlaWindows()
    {
        SetHighContrast(false);
        ExThemer.FollowHighContrast = true;
        ExThemer.HighContrastOverride = null;
    }

    [TestMethod]
    public void CreateHighContrast_SystemovyVzhladAFarbyKontrastnejTemy()
    {
        var theme = ExTheme.CreateHighContrast(Dark);

        Assert.IsTrue(theme.IsHighContrast);
        Assert.AreEqual(ExLook.System, theme.Look);
        Assert.IsFalse(theme.DarkScrollBars);
        Assert.AreEqual(SystemColors.WindowFrame, theme.BorderColor);
        Assert.AreEqual(SystemColors.Highlight, theme.AccentColor);
        Assert.AreEqual(SystemColors.Window, theme.BoxBackColor);
        Assert.AreEqual("Dnes:", theme.TodayText);
        Assert.IsFalse(Dark.IsHighContrast);
    }

    [TestMethod]
    public void Apply_VysokyKontrast_SystemovyVzhladASystemoveFarbyNamiestoTemy()
    {
        ExThemer.HighContrastOverride = true;
        using var box = new ExTextBox();
        using var button = new ExButton();

        ExThemer.Apply(box, Dark);
        ExThemer.Apply(button, Dark);

        Assert.AreEqual(ExLook.System, box.Look);
        Assert.AreEqual(SystemColors.Window, box.BackColor);
        Assert.AreEqual(ExLook.System, button.Look);
    }

    [TestMethod]
    public void Apply_VlastnyVzhladZNavrhu_VoVysokomKontrasteSystemovy()
    {
        ExThemer.HighContrastOverride = true;
        using var check = new ExCheckBox { Look = ExLook.Windows11 };

        ExThemer.Apply(check, new ExTheme { Look = ExLook.System });

        Assert.AreEqual(ExLook.System, check.Look);
    }

    [TestMethod]
    public void ZmenaKontrastu_TemyPrvkovSaPouzijuZnovaAZmenaSaOhlasi()
    {
        using var panel = new ExTableLayoutPanel();
        var box = new ExTextBox();
        panel.Controls.Add(box);
        var raised = 0;
        void OnChanged(object? sender, EventArgs e) => raised++;
        ExThemer.HighContrastChanged += OnChanged;
        try
        {
            ExThemer.Apply(panel, Dark);
            Assert.AreEqual(ExLook.Windows11, box.Look);

            SetHighContrast(true);
            Assert.AreEqual(ExLook.System, box.Look);
            Assert.AreEqual(SystemColors.Window, box.BackColor);

            // po vypnuti sa vrati tema aplikacie
            SetHighContrast(false);
            Assert.AreEqual(ExLook.Windows11, box.Look);
            Assert.AreEqual(Color.Black, box.BackColor);
            Assert.AreEqual(2, raised);
        }
        finally
        {
            ExThemer.HighContrastChanged -= OnChanged;
        }
    }

    [TestMethod]
    public void FollowHighContrast_Vypnute_TemaAplikacieOstava()
    {
        ExThemer.HighContrastOverride = true;
        ExThemer.FollowHighContrast = false;
        using var button = new ExButton();

        ExThemer.Apply(button, Dark);

        Assert.IsFalse(ExThemer.IsHighContrast);
        Assert.AreEqual(ExLook.Windows11, button.Look);
    }

    [TestMethod]
    public void ExMessageBoxForm_VysokyKontrast_TlacidlaKresliWindowsBezFariebStylu()
    {
        ExThemer.HighContrastOverride = true;
        using var font = new Font("Segoe UI", 10f);
        var style = new ExMessageBoxStyle { Look = ExLook.Windows11, ButtonBackColor = Color.Black, ButtonsFont = font };

        using var form = new ExMessageBoxForm(style);

        Assert.AreEqual(ExLook.System, form.bOK.Look);
        Assert.IsNull(form.Style!.ButtonBackColor);
        Assert.AreSame(font, form.Style.ButtonsFont);
    }

    [TestMethod]
    public void ExLineSeparator_VysokyKontrast_CiaraFarbouRamov()
    {
        ExThemer.HighContrastOverride = true;
        using var line = new ExLineSeparator { Size = new Size(40, 9), LineColor = Color.Red, BackColor = Color.White };
        using var bitmap = new Bitmap(line.Width, line.Height);

        line.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));

        Assert.AreEqual(SystemColors.WindowFrame.ToArgb(), bitmap.GetPixel(20, 4).ToArgb());
    }

    // prepne vysoky kontrast ako Windows: zmena nastaveni po zapnuti alebo vypnuti
    private static void SetHighContrast(bool on)
    {
        ExThemer.HighContrastOverride = on;
        ExThemer.OnUserPreferenceChanged(null, new UserPreferenceChangedEventArgs(UserPreferenceCategory.Accessibility));
    }
}

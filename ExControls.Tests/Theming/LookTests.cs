namespace ExControls.Tests.Theming;

/// <summary>
/// Look of the controls (<see cref="ExLook" />): the theme's look wins over the designed one, the system look keeps the designed one,
/// and the obsolete <c>DefaultStyle</c> and <see cref="ExTheme.UseSystemStyle" /> map onto <see cref="ExLook" />.
/// </summary>
[STATestClass]
public class LookTests
{
    [TestMethod]
    public void Look_NovyPrvok_KresliWindows()
    {
        using var button = new ExButton();
        using var check = new ExCheckBox();
        using var combo = new ExComboBox();

        Assert.AreEqual(ExLook.System, button.Look);
        Assert.AreEqual(ExLook.System, check.Look);
        Assert.AreEqual(ExLook.System, combo.Look);
    }

    [TestMethod]
    public void Look_NovaTema_VzhladPodlaVerzieWindows()
    {
        var theme = new ExTheme();

        Assert.AreEqual(ExTools.WindowsLook, theme.Look);
        Assert.AreNotEqual(ExLook.System, ExTools.WindowsLook);
    }

    [TestMethod]
    public void ApplyTheme_VzhladTemy_PrevezmePrvokAjSoSystemovymVzhladom()
    {
        using var button = new ExButton();

        ExThemer.Apply(button, new ExTheme { Look = ExLook.Windows11 });
        Assert.AreEqual(ExLook.Windows11, button.Look);

        ExThemer.Apply(button, new ExTheme { Look = ExLook.Windows10 });
        Assert.AreEqual(ExLook.Windows10, button.Look);

        ExThemer.Apply(button, new ExTheme { Look = ExLook.System });
        Assert.AreEqual(ExLook.System, button.Look);
    }

    [TestMethod]
    public void ApplyTheme_SystemovaTema_PonechaNavrhnutyVzhlad()
    {
        using var check = new ExCheckBox { Look = ExLook.Windows10 };

        ExThemer.Apply(check, new ExTheme { Look = ExLook.System });
        Assert.AreEqual(ExLook.Windows10, check.Look);

        ExThemer.Apply(check, new ExTheme { Look = ExLook.Windows11 });
        Assert.AreEqual(ExLook.Windows11, check.Look);

        // navrat k systemovej teme vrati navrhnuty vzhlad, nie vzhlad predchadzajucej temy
        ExThemer.Apply(check, new ExTheme { Look = ExLook.System });
        Assert.AreEqual(ExLook.Windows10, check.Look);
    }

    [TestMethod]
    public void LookChanged_ZmenaVzhladu_VyvolaSaRaz()
    {
        using var box = new ExTextBox();
        var count = 0;
        box.LookChanged += (_, _) => count++;

        box.Look = ExLook.Windows11;
        box.Look = ExLook.Windows11;

        Assert.AreEqual(1, count);
    }

#pragma warning disable CS0618 // zastarane DefaultStyle a UseSystemStyle - testuje sa ich prevod na Look
    [TestMethod]
    public void DefaultStyle_False_VzhladPodlaVerzieWindows()
    {
        using var button = new ExButton { DefaultStyle = false };

        Assert.AreEqual(ExTools.WindowsLook, button.Look);
        Assert.IsFalse(button.DefaultStyle);

        button.DefaultStyle = true;
        Assert.AreEqual(ExLook.System, button.Look);
        Assert.IsTrue(button.DefaultStyle);
    }

    [TestMethod]
    public void DefaultStyle_False_PonechaZvolenyVzhlad()
    {
        using var combo = new ExComboBox { Look = ExLook.Windows10 };

        combo.DefaultStyle = false;

        Assert.AreEqual(ExLook.Windows10, combo.Look);
    }

    [TestMethod]
    public void DefaultStyleChanged_ZmenaVzhladu_VyvolaSa()
    {
        using var radio = new ExRadioButton();
        var count = 0;
        radio.DefaultStyleChanged += (_, _) => count++;

        radio.Look = ExLook.Windows10;

        Assert.AreEqual(1, count);
    }

    [TestMethod]
    public void UseSystemStyle_PrevedieSaNaVzhlad()
    {
        var theme = new ExTheme { Look = ExLook.Windows10, UseSystemStyle = true };
        Assert.AreEqual(ExLook.System, theme.Look);
        Assert.IsTrue(theme.UseSystemStyle);

        theme.UseSystemStyle = false;
        Assert.AreEqual(ExTools.WindowsLook, theme.Look);
        Assert.IsFalse(theme.UseSystemStyle);

        theme.Look = ExLook.Windows10;
        theme.UseSystemStyle = false;
        Assert.AreEqual(ExLook.Windows10, theme.Look);
    }
#pragma warning restore CS0618

    [TestMethod]
    [DataRow(ExLook.System, typeof(Windows10Renderer))]
    [DataRow(ExLook.Windows10, typeof(Windows10Renderer))]
    [DataRow(ExLook.Windows11, typeof(Windows11Renderer))]
    public void Renderer_PodlaVzhladu(ExLook look, Type expected) =>
        Assert.AreEqual(expected, ExRenderer.For(look).GetType());
}

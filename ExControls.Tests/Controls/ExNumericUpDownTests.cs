namespace ExControls.Tests.Controls;

/// <summary>
/// NumericUpDown vo vzhladoch Windows 10 a 11: tlacidla spinu su vo vnutri ramu pola ako vo Windows, takze ram ide aj
/// okolo nich.
/// </summary>
[STATestClass]
public class ExNumericUpDownTests
{
    [TestMethod]
    [DataRow(ExLook.Windows10)]
    [DataRow(ExLook.Windows11)]
    public void Tlacidla_VoVnutriRamuPola(ExLook look)
    {
        using var box = new ExNumericUpDown { Look = look, Width = 80 };
        box.CreateControl();
        box.PerformLayout();

        var buttons = box.Controls.Cast<Control>().Single(control => control is not TextBoxBase);
        Assert.IsGreaterThanOrEqualTo(1, buttons.Top);
        Assert.IsLessThanOrEqualTo(box.ClientSize.Width - 1, buttons.Right);
        Assert.IsLessThanOrEqualTo(box.ClientSize.Height - 1, buttons.Bottom);
    }
}

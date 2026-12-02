using ExControls.Providers;

namespace ExControls.Tests.Controls;

/// <summary>
/// Zoznam akcii Spat/Znovu: naplnenie z historie, vyber akcii po kurzor, volba poslednej akcie a text s poctom akcii.
/// </summary>
[STATestClass]
public class UndoRedoActionChooserTests
{
    private sealed class Command(string name) : IUndoRedoCommand
    {
        public string CommandName => name;
        public void Undo() { }
        public void Redo() { }
    }

    private static readonly Command A = new("a"), B = new("b"), C = new("c");

    private static UndoRedoActionChooser CreateChooser()
    {
        var chooser = new UndoRedoActionChooser { CountText = count => $"Undo {count}" };
        chooser.SetCommands([A, B, C]);
        return chooser;
    }

    [TestMethod]
    public void SetCommands_VyberiePrvuAkciu()
    {
        using var chooser = CreateChooser();

        Assert.AreEqual("Undo 1", chooser.CountLabelText);
        Assert.IsNull(chooser.FinalCommand);
    }

    [TestMethod]
    public void VyberPoAkciu_TextSPoctomVybranych()
    {
        using var chooser = CreateChooser();

        chooser.SelectUpTo(2);

        Assert.AreEqual("Undo 3", chooser.CountLabelText);
    }

    [TestMethod]
    public void Volba_FinalCommandJeZvolenaAkciaAUdalostSaVyvola()
    {
        using var chooser = CreateChooser();
        var chosen = 0;
        chooser.CommandChosen += (_, _) => chosen++;

        chooser.Choose(1);

        Assert.AreSame(B, chooser.FinalCommand);
        Assert.AreEqual(1, chosen);
        Assert.AreEqual("Undo 2", chooser.CountLabelText);
    }

    [TestMethod]
    public void OnShown_ZrusiVolbuAVyberiePrvuAkciu()
    {
        using var chooser = CreateChooser();
        chooser.Choose(2);

        chooser.OnShown();

        Assert.IsNull(chooser.FinalCommand);
        Assert.AreEqual("Undo 1", chooser.CountLabelText);
    }

    [TestMethod]
    public void PredvolenyText_JednaAViacAkcii()
    {
        using var chooser = new UndoRedoActionChooser();
        chooser.SetCommands([A, B, C]);
        Assert.AreEqual("1 action", chooser.CountLabelText);

        chooser.SelectUpTo(2);
        Assert.AreEqual("3 actions", chooser.CountLabelText);
    }

    [TestMethod]
    public void OtvoreniePonuky_ZrusiPredchadzajucuVolbu()
    {
        using var dropDown = new TestDropDown();
        dropDown.Chooser.SetCommands([A, B]);
        dropDown.Chooser.Choose(1);

        dropDown.RaiseOpening();

        Assert.IsNull(dropDown.Chooser.FinalCommand);
    }

    [TestMethod]
    public void Ponuka_MaVelkostZoznamu()
    {
        using var dropDown = new ToolStripUndoRedoActionChooser();
        dropDown.Chooser.SetCommands([A, B]);

        var size = dropDown.GetPreferredSize(Size.Empty);

        Assert.IsTrue(size.Width >= dropDown.Chooser.Width && size.Height >= dropDown.Chooser.Height, size.ToString());
    }

    private sealed class TestDropDown : ToolStripUndoRedoActionChooser
    {
        public void RaiseOpening() => OnOpening(new System.ComponentModel.CancelEventArgs());
    }
}

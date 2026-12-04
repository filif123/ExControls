namespace ExControls.Tests.Theming;

/// <summary>
/// Tema prvkov, ktore predtym stylovali len obsluhy programu (ExLabel, ExListBox, ExRichTextBox, ExTreeView, ExPropertyGrid):
/// vlastny styl, navrat do systemoveho stylu a prvky s vlastnym stylom alebo bez okraja z navrhu.
/// </summary>
[STATestClass]
public class ThemeableControlsTests
{
    private static readonly ExTheme Dark = new()
    {
        DarkScrollBars = true,
        PanelBackColor = Color.FromArgb(43, 45, 48), PanelForeColor = Color.White,
        BoxBackColor = Color.Black, BoxForeColor = Color.White,
        ButtonBackColor = Color.FromArgb(60, 60, 60), ButtonForeColor = Color.Gainsboro,
        BorderColor = Color.Gray, HighlightBackColor = Color.SteelBlue, HighlightForeColor = Color.White,
        MarkColor = Color.Orange, LabelForeColor = Color.Silver
    };

    private static readonly ExTheme Light = new() { Look = ExLook.System };

    [TestMethod]
    public void ExLabel_TmavaTema_ZakazanyTextZoslabenyKPozadiu()
    {
        using var label = new ExLabel();

        ExThemer.Apply(label, Dark);
        Assert.AreEqual(Dark.LabelForeColor, label.ForeColor);
        Assert.AreEqual(ExThemer.DisabledTextColor(Dark.LabelForeColor, Dark.PanelBackColor), label.DisabledForeColor);

        ExThemer.Apply(label, Light);
        Assert.AreEqual(Color.DimGray, label.DisabledForeColor);
    }

    [TestMethod]
    public void ExListBox_PoTmavejTeme_SystemovyStylKresliZoznamSam()
    {
        using var list = new ExListBox();

        ExThemer.Apply(list, Dark);
        Assert.AreNotEqual(ExLook.System, list.Look);
        Assert.AreEqual(DrawMode.OwnerDrawFixed, list.NativeDrawMode);
        Assert.AreEqual(BorderStyle.FixedSingle, list.BorderStyle);
        Assert.AreEqual(Dark.HighlightForeColor, list.SelectedRowForeColor);

        // DrawMode.OwnerDrawFixed by v predvolenom style ostal a polozky by nikto nekreslil
        ExThemer.Apply(list, Light);
        Assert.AreEqual(ExLook.System, list.Look);
        Assert.AreEqual(DrawMode.Normal, list.NativeDrawMode);
        Assert.AreEqual(BorderStyle.Fixed3D, list.BorderStyle);
    }

    [TestMethod]
    public void ExListBox_VlastnyStylZNavrhu_OstaneAjPriSystemovomStyle()
    {
        using var list = new ExListBox { Look = ExLook.Windows10 };

        ExThemer.Apply(list, Light);

        Assert.AreNotEqual(ExLook.System, list.Look);
    }

    [TestMethod]
    public void ExRichTextBox_BezOkraja_OstaneVPredvolenomStyleSFarbamiTemy()
    {
        using var box = new ExRichTextBox { BorderStyle = BorderStyle.None };

        ExThemer.Apply(box, Dark);

        Assert.AreEqual(ExLook.System, box.Look);
        Assert.AreEqual(Dark.BoxBackColor, box.BackColor);
    }

    [TestMethod]
    public void ExRichTextBox_SOkrajom_VlastnyStylASpatSystemovy()
    {
        using var box = new ExRichTextBox();

        ExThemer.Apply(box, Dark);
        Assert.AreNotEqual(ExLook.System, box.Look);
        Assert.AreEqual(Dark.BorderColor, box.BorderColor);

        ExThemer.Apply(box, Light);
        Assert.AreEqual(ExLook.System, box.Look);
        Assert.AreEqual(Color.DimGray, box.BorderColor);
    }

    [TestMethod]
    public void ExTreeView_TmavaTema_RamikFixedSingleASpatPovodny()
    {
        using var tree = new ExTreeView();

        ExThemer.Apply(tree, Dark);
        Assert.AreEqual(BorderStyle.FixedSingle, tree.BorderStyle);
        Assert.AreEqual(Dark.BoxBackColor, tree.BackColor);

        ExThemer.Apply(tree, Light);
        Assert.AreEqual(BorderStyle.Fixed3D, tree.BorderStyle);
    }

    [TestMethod]
    public void ExTreeView_BezOkraja_OstaneBezOkraja()
    {
        using var tree = new ExTreeView { BorderStyle = BorderStyle.None };

        ExThemer.Apply(tree, Dark);

        Assert.AreEqual(BorderStyle.None, tree.BorderStyle);
    }

    [TestMethod]
    public void ExPropertyGrid_TmavaTema_FarbyMriezkyASpatPovodne()
    {
        using var grid = new ExPropertyGrid();
        var original = grid.ViewBackColor;

        ExThemer.Apply(grid, Dark);
        Assert.AreEqual(Dark.BoxBackColor, grid.ViewBackColor);
        Assert.AreEqual(Dark.PanelBackColor, grid.InnerToolStrip!.BackColor);

        ExThemer.Apply(grid, Light);
        Assert.AreEqual(original, grid.ViewBackColor);
    }
}

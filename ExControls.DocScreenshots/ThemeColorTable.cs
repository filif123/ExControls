namespace ExControls.DocScreenshots;

/// <summary>
/// Farby ponuk a panelov nastrojov podla temy (ako MenuRenderer v ExControlsTester).
/// </summary>
internal sealed class ThemeColorTable(ExTheme theme) : ProfessionalColorTable
{
    public override Color MenuStripGradientBegin => theme.PanelBackColor;
    public override Color MenuStripGradientEnd => theme.PanelBackColor;
    public override Color ToolStripGradientBegin => theme.PanelBackColor;
    public override Color ToolStripGradientMiddle => theme.PanelBackColor;
    public override Color ToolStripGradientEnd => theme.PanelBackColor;
    public override Color ToolStripBorder => theme.PanelBackColor;
    public override Color MenuItemSelected => theme.HighlightBackColor;
    public override Color MenuItemSelectedGradientBegin => theme.HighlightBackColor;
    public override Color MenuItemSelectedGradientEnd => theme.HighlightBackColor;
    public override Color MenuItemPressedGradientBegin => theme.BoxBackColor;
    public override Color MenuItemPressedGradientMiddle => theme.BoxBackColor;
    public override Color MenuItemPressedGradientEnd => theme.BoxBackColor;
    public override Color MenuItemBorder => theme.BorderColor;
    public override Color MenuBorder => theme.BorderColor;
    public override Color ToolStripDropDownBackground => theme.BoxBackColor;
    public override Color ImageMarginGradientBegin => theme.BoxBackColor;
    public override Color ImageMarginGradientMiddle => theme.BoxBackColor;
    public override Color ImageMarginGradientEnd => theme.BoxBackColor;
    public override Color SeparatorDark => theme.BorderColor;
    public override Color SeparatorLight => theme.PanelBackColor;
    public override Color ButtonSelectedHighlight => theme.HighlightBackColor;
    public override Color ButtonSelectedGradientBegin => theme.HighlightBackColor;
    public override Color ButtonSelectedGradientMiddle => theme.HighlightBackColor;
    public override Color ButtonSelectedGradientEnd => theme.HighlightBackColor;
    public override Color ButtonSelectedBorder => theme.HighlightBackColor;
    public override Color ButtonCheckedGradientBegin => theme.HighlightBackColor;
    public override Color ButtonCheckedGradientMiddle => theme.HighlightBackColor;
    public override Color ButtonCheckedGradientEnd => theme.HighlightBackColor;
    public override Color CheckBackground => theme.HighlightBackColor;
    public override Color CheckSelectedBackground => theme.HighlightBackColor;
    public override Color CheckPressedBackground => theme.HighlightBackColor;
}

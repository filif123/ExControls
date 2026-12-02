namespace ExControls;

/// <summary>
/// Farby panela nastrojov podla temy - pre panely v prvkoch kniznice (nastroje <see cref="ExPropertyGrid" />), ked program
/// nezaregistroval vlastnu obsluhu pre <see cref="ToolStrip" />.
/// </summary>
internal sealed class ThemeToolStripColors(ExTheme theme) : ProfessionalColorTable
{
    public override Color ToolStripGradientBegin => theme.PanelBackColor;
    public override Color ToolStripGradientMiddle => theme.PanelBackColor;
    public override Color ToolStripGradientEnd => theme.PanelBackColor;
    public override Color ToolStripBorder => theme.PanelBackColor;
    public override Color ButtonSelectedHighlight => theme.HighlightBackColor;
    public override Color ButtonSelectedGradientBegin => theme.HighlightBackColor;
    public override Color ButtonSelectedGradientMiddle => theme.HighlightBackColor;
    public override Color ButtonSelectedGradientEnd => theme.HighlightBackColor;
    public override Color ButtonSelectedBorder => theme.HighlightBackColor;
    public override Color ButtonPressedGradientBegin => theme.HighlightBackColor;
    public override Color ButtonPressedGradientMiddle => theme.HighlightBackColor;
    public override Color ButtonPressedGradientEnd => theme.HighlightBackColor;
    public override Color ButtonPressedBorder => theme.HighlightBackColor;
    public override Color ButtonCheckedGradientBegin => theme.HighlightBackColor;
    public override Color ButtonCheckedGradientMiddle => theme.HighlightBackColor;
    public override Color ButtonCheckedGradientEnd => theme.HighlightBackColor;
    public override Color ButtonCheckedHighlight => theme.HighlightBackColor;
    public override Color ButtonCheckedHighlightBorder => theme.HighlightBackColor;
    public override Color SeparatorDark => theme.BorderColor;
    public override Color SeparatorLight => theme.PanelBackColor;
}

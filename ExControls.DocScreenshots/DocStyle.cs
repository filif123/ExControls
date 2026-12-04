namespace ExControls.DocScreenshots;

/// <summary>
/// Vzhlad snimky: systemovy styl Windows, svetla alebo tmava tema (rovnake farby ako ExControlsTester a ukazka v docs).
/// </summary>
/// <param name="Name">pripona suboru snimky (button-dark.png)</param>
/// <param name="Theme">tema pouzita na prvky</param>
/// <param name="IsDark">tmavy titulok okna a tmave posuvniky</param>
internal sealed record DocStyle(string Name, ExTheme Theme, bool IsDark)
{
    public static DocStyle System { get; } = new("system", new ExTheme { Look = ExLook.System }, false);

    public static DocStyle Light { get; } = new("light", new ExTheme
    {
        PanelBackColor = Color.FromArgb(247, 248, 250),
        PanelForeColor = Color.Black,
        BoxBackColor = Color.White,
        BoxForeColor = Color.Black,
        ButtonBackColor = Color.FromArgb(235, 236, 240),
        ButtonForeColor = Color.Black,
        BorderColor = Color.FromArgb(200, 202, 208),
        HighlightBackColor = Color.FromArgb(211, 226, 250),
        HighlightForeColor = Color.Black,
        MarkColor = Color.Black,
        LabelForeColor = Color.Black
    }, false);

    public static DocStyle Dark { get; } = new("dark", new ExTheme
    {
        DarkScrollBars = true,
        PanelBackColor = Color.FromArgb(43, 45, 48),
        PanelForeColor = Color.FromArgb(223, 225, 229),
        BoxBackColor = Color.FromArgb(30, 31, 34),
        BoxForeColor = Color.FromArgb(223, 225, 229),
        ButtonBackColor = Color.FromArgb(57, 59, 64),
        ButtonForeColor = Color.FromArgb(223, 225, 229),
        BorderColor = Color.FromArgb(78, 81, 87),
        HighlightBackColor = Color.FromArgb(46, 67, 110),
        HighlightForeColor = Color.White,
        MarkColor = Color.FromArgb(223, 225, 229),
        LabelForeColor = Color.FromArgb(223, 225, 229),
        AccentColor = Color.FromArgb(96, 205, 255),
        AccentForeColor = Color.Black
    }, true);

    public static IReadOnlyList<DocStyle> All { get; } = [System, Light, Dark];
}

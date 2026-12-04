namespace ExControls;

/// <summary>
/// Color theme of controls. Ex* controls apply it through <see cref="IThemeable" />, other controls through handlers
/// registered in <see cref="ExThemer" />.
/// </summary>
public sealed class ExTheme
{
    /// <summary>
    /// Gets or sets the look of Ex* controls. <see cref="ExLook.System" /> lets Windows draw them and restores what the
    /// custom look changed; the other looks draw the controls in the colors of the theme. Defaults to the look of the running
    /// Windows version (<see cref="ExTools.WindowsLook" />).
    /// </summary>
    public ExLook Look { get; set; } = ExTools.WindowsLook;

    /// <summary>
    /// Gets or sets whether controls use the system style. Obsolete: use <see cref="Look" />.
    /// </summary>
    /// <remarks>
    /// <see langword="true" /> sets <see cref="ExLook.System" />, <see langword="false" /> keeps a custom look or sets the look of
    /// the running Windows version (<see cref="ExTools.WindowsLook" />).
    /// </remarks>
    [Obsolete("Use Look: ExLook.System is the system style, the other looks are drawn by the controls.")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool UseSystemStyle
    {
        get => Look == ExLook.System;
        set => Look = ExLookCompat.FromDefaultStyle(value, Look);
    }

    /// <summary>
    /// Gets or sets the accent color of the Windows 10 and Windows 11 looks: the border of the default button and of
    /// controls under the mouse, checked check boxes and radio buttons (Windows 11) and the focus border or line of text
    /// boxes. The default is the accent of Win32 controls in Windows 11 (#0067C0), which Windows uses whatever accent
    /// color the user chose.
    /// </summary>
    public Color AccentColor { get; set; } = ExColors.Windows11Accent;

    /// <summary>
    /// Gets or sets the color of marks drawn on <see cref="AccentColor" /> (check mark, radio button dot).
    /// </summary>
    public Color AccentForeColor { get; set; } = Color.White;

    /// <summary>
    /// Gets or sets whether scroll bars are dark (Windows theme DarkMode_Explorer).
    /// </summary>
    public bool DarkScrollBars { get; set; }

    /// <summary>
    /// Gets or sets the background of panels, forms and menus.
    /// </summary>
    public Color PanelBackColor { get; set; } = SystemColors.Control;

    /// <summary>
    /// Gets or sets the text color of panels, forms and menus.
    /// </summary>
    public Color PanelForeColor { get; set; } = SystemColors.ControlText;

    /// <summary>
    /// Gets or sets the background of boxes (text, lists, grids).
    /// </summary>
    public Color BoxBackColor { get; set; } = SystemColors.Window;

    /// <summary>
    /// Gets or sets the text color of boxes.
    /// </summary>
    public Color BoxForeColor { get; set; } = SystemColors.WindowText;

    /// <summary>
    /// Gets or sets the background of buttons and headers.
    /// </summary>
    public Color ButtonBackColor { get; set; } = SystemColors.Control;

    /// <summary>
    /// Gets or sets the text color of buttons and headers.
    /// </summary>
    public Color ButtonForeColor { get; set; } = SystemColors.ControlText;

    /// <summary>
    /// Gets or sets the color of borders.
    /// </summary>
    public Color BorderColor { get; set; } = SystemColors.ControlDark;

    /// <summary>
    /// Gets or sets the highlight background (selection, hover, focus).
    /// </summary>
    public Color HighlightBackColor { get; set; } = SystemColors.Highlight;

    /// <summary>
    /// Gets or sets the highlight text color.
    /// </summary>
    public Color HighlightForeColor { get; set; } = SystemColors.HighlightText;

    /// <summary>
    /// Gets or sets the color of marks (check mark, radio button, week numbers).
    /// </summary>
    public Color MarkColor { get; set; } = SystemColors.ControlText;

    /// <summary>
    /// Gets or sets the text color of labels.
    /// </summary>
    public Color LabelForeColor { get; set; } = SystemColors.ControlText;

    /// <summary>
    /// Gets or sets the text of the Today button in the calendar; <see langword="null" /> = keep it.
    /// </summary>
    public string? TodayText { get; set; }

    /// <summary>
    /// Gets whether this is the theme of a Windows contrast theme (<see cref="CreateHighContrast" />): Ex* controls take the
    /// system look whatever look they have.
    /// </summary>
    public bool IsHighContrast { get; private set; }

    /// <summary>
    /// Creates the theme that <see cref="ExThemer" /> applies instead of the application theme while a Windows contrast
    /// theme is on (<see cref="ExThemer.IsHighContrast" />): the system look, the system colors of the contrast theme
    /// (borders in <see cref="SystemColors.WindowFrame" />, the accent in <see cref="SystemColors.Highlight" />) and no dark
    /// scroll bars.
    /// </summary>
    /// <param name="source">theme whose texts (<see cref="TodayText" />) the contrast theme keeps, or <see langword="null" /></param>
    /// <returns>a new contrast theme</returns>
    public static ExTheme CreateHighContrast(ExTheme? source = null) => new()
    {
        Look = ExLook.System,
        IsHighContrast = true,
        AccentColor = SystemColors.Highlight,
        AccentForeColor = SystemColors.HighlightText,
        BorderColor = SystemColors.WindowFrame,
        TodayText = source?.TodayText
    };
}

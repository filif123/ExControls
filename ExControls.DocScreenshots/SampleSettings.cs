using System.ComponentModel;

namespace ExControls.DocScreenshots;

/// <summary>
/// Objekt s vlastnostami pre snimku ExPropertyGrid.
/// </summary>
internal sealed class SampleSettings
{
    [Category("Appearance")]
    [Description("Text shown in the title of the window.")]
    public string Title { get; set; } = "Demo";

    [Category("Appearance")]
    [Description("Background color of the window.")]
    public Color BackColor { get; set; } = Color.FromArgb(43, 45, 48);

    [Category("Appearance")]
    [Description("Whether the window uses the dark theme.")]
    public bool DarkMode { get; set; } = true;

    [Category("Layout")]
    [Description("Size of the window in pixels.")]
    public Size Size { get; set; } = new(800, 600);

    [Category("Layout")]
    [Description("Docking of the window.")]
    public DockStyle Dock { get; set; } = DockStyle.Fill;

    [Category("Behavior")]
    [Description("Whether the window can be resized.")]
    public bool Resizable { get; set; } = true;

    [Category("Behavior")]
    [Description("Number of recently opened files to remember.")]
    public int RecentFiles { get; set; } = 10;
}

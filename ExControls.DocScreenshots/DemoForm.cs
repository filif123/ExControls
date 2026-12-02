namespace ExControls.DocScreenshots;

/// <summary>
/// ExForm na snimku vlastneho zahlavia: zobrazi sa bez aktivacie a mimo panela uloh, aktivne zahlavie mu nastavi
/// <see cref="WindowCapture.ShowAsActive" />.
/// </summary>
internal sealed class DemoForm : ExForm
{
    public DemoForm()
    {
        StartPosition = FormStartPosition.Manual;
        Location = new Point(40, 40);
        ShowInTaskbar = false;
        TopMost = true;
        AutoScaleMode = AutoScaleMode.None;
        Controls.Add(_focus);
    }

    // okno sa aj tak moze aktivovat (harness nema popredne okno) - fokus si vezme neviditelne tlacidlo mimo plochy,
    // prvky sceny potom nemaju oznaceny text, kurzor ani ramcek fokusu
    private readonly Button _focus = new() { Location = new Point(-100, -100), Size = new Size(1, 1), TabIndex = 0 };

    protected override bool ShowWithoutActivation => true;

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        ActiveControl = _focus;
    }
}

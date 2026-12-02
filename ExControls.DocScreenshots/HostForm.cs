namespace ExControls.DocScreenshots;

/// <summary>
/// Okno bez okraja, na ktorom sa nafoti scena: zobrazi sa navrchu bez aktivacie (neukradne fokus, prvky su v beznom stave
/// bez kurzora a rameceka fokusu) a mimo panela uloh.
/// </summary>
internal sealed class HostForm : Form
{
    public HostForm(Size clientSize)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(40, 40);
        ShowInTaskbar = false;
        // snimka je kopia obrazovky - okno nesmie nic zakryvat
        TopMost = true;
        AutoScaleMode = AutoScaleMode.None;
        Controls.Add(_focus);
        ClientSize = clientSize;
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

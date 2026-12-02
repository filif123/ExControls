using ExControls.Providers;

namespace ExControls.DocScreenshots;

/// <summary>
/// Prikaz historie pre snimku zoznamu akcii - len nazov, Spat a Znovu nic nerobia.
/// </summary>
internal sealed class DemoCommand(string name) : IUndoRedoCommand
{
    public string CommandName => name;

    public void Undo()
    {
    }

    public void Redo()
    {
    }
}

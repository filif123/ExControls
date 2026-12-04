namespace ExControls.Controls;

/// <summary>
/// Control of this library that can draw itself in one of the looks (<see cref="ExLook" />) besides the Windows style.
/// </summary>
public interface IExControl
{
    /// <summary>
    /// Gets or sets the look of the control; <see cref="ExLook.System" /> = Windows draws it, the other looks draw it with
    /// the colors of the control.
    /// </summary>
    public ExLook Look { get; set; }

    /// <summary>Occurs when the <see cref="Look" /> property changed.</summary>
    public event EventHandler LookChanged;
}

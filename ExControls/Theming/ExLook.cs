namespace ExControls;

/// <summary>
/// Look of Ex* controls: the shapes of buttons, check boxes, borders and other parts. The colors come from the control's
/// properties (set by <see cref="ExTheme" />), so every look works with a light, dark or custom palette.
/// </summary>
public enum ExLook
{
    /// <summary>
    /// Windows draws the control with its visual styles; the custom colors of the control are not used.
    /// </summary>
    System,

    /// <summary>
    /// The control draws itself like a Windows 10 control, in its own colors.
    /// </summary>
    Windows10,

    /// <summary>
    /// The control draws itself like a Windows 11 control, in its own colors.
    /// </summary>
    Windows11
}

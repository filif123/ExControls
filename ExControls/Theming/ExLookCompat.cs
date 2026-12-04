namespace ExControls;

/// <summary>
/// Prevod zastaraneho DefaultStyle a UseSystemStyle (ExControls 2) na <see cref="ExLook" />.
/// </summary>
internal static class ExLookCompat
{
    internal const string DefaultStyleMessage =
        "Use Look: ExLook.System is the Windows style, the other looks are drawn by the control. DefaultStyle will be removed in ExControls 4.";

    internal const string DefaultStyleChangedMessage = "Use LookChanged. DefaultStyleChanged will be removed in ExControls 4.";

    /// <summary>
    /// Vzhlad podla DefaultStyle: <see langword="true" /> = systemovy, <see langword="false" /> ponecha vlastny vzhlad, inak vzhlad
    /// beziacich Windows.
    /// </summary>
    internal static ExLook FromDefaultStyle(bool defaultStyle, ExLook current) =>
        defaultStyle ? ExLook.System : current == ExLook.System ? ExTools.WindowsLook : current;
}

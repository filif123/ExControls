namespace ExControls;

/// <summary>
/// Farby tlacidla z vlastnosti prvku; farby stavov (mys, stlacenie, zakazane) dopocita renderer, ak ich prvok nezada.
/// </summary>
/// <param name="Back">pozadie tlacidla</param>
/// <param name="Border">okraj tlacidla</param>
/// <param name="Accent">okraj predvoleneho tlacidla a tlacidla pod mysou, nadych pozadia pod mysou</param>
/// <param name="Parent">pozadie pod tlacidlom (zaoblene rohy, zakazane tlacidlo)</param>
/// <param name="HotBack">pozadie pod mysou (prazdne = nadych akcentu)</param>
/// <param name="PressedBack">pozadie stlaceneho tlacidla (prazdne = silnejsi nadych akcentu)</param>
/// <param name="HotBorder">okraj pod mysou (prazdny = akcent)</param>
/// <param name="PressedBorder">okraj stlaceneho tlacidla (prazdny = tmavsi akcent)</param>
/// <param name="FocusBorder">okraj tlacidla s fokusom (prazdny = bezny okraj)</param>
/// <param name="BorderSize">hrubka okraja vo vzhlade Windows 10 (0 = bez okraja)</param>
internal readonly record struct ButtonColors(
    Color Back, Color Border, Color Accent, Color Parent, Color HotBack = default, Color PressedBack = default,
    Color HotBorder = default, Color PressedBorder = default, Color FocusBorder = default, int BorderSize = 1);

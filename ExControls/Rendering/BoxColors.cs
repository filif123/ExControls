namespace ExControls;

/// <summary>
/// Farby ramu boxu (textove pole, zoznam) z vlastnosti prvku.
/// </summary>
/// <param name="Border">bezny ram (textove pole vo vzhlade Windows 11 ho pouzije len bez farieb pola)</param>
/// <param name="Highlight">ram zoznamu pod mysou alebo s fokusom</param>
/// <param name="DisabledBorder">ram zakazaneho prvku</param>
/// <param name="Back">pozadie pola (vnutorny ram textoveho pola)</param>
/// <param name="Fore">text pola - k nemu sa stmavi ram pola pod mysou (Windows 10), z neho su tahy pola (Windows 11)</param>
/// <param name="Accent">ram pola s fokusom (Windows 10), spodna ciara pola s fokusom (Windows 11); prazdna = akcent Windows 11</param>
internal readonly record struct BoxColors(
    Color Border, Color Highlight, Color DisabledBorder, Color Back = default, Color Fore = default, Color Accent = default);

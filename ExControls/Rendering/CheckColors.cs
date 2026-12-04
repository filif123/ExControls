namespace ExControls;

/// <summary>
/// Farby checkboxu alebo radia z vlastnosti prvku.
/// </summary>
/// <param name="Border">okraj stvorceka alebo kruhu</param>
/// <param name="Box">vypln stvorceka alebo kruhu</param>
/// <param name="Mark">znacka (fajka, bodka); vo vzhlade Windows 11 aj farba textu, ku ktorej sa stmavi vypln pod mysou</param>
/// <param name="Highlight">nahradny akcent, ak prvok akcent nezada</param>
/// <param name="Disabled">okraj a znacka zakazaneho prvku</param>
/// <param name="Accent">vo vzhlade Windows 10 okraj a znacka pod mysou a pri stlaceni, vo vzhlade Windows 11 vypln zaskrtnuteho
/// stvorceka alebo vybraneho kruhu (prazdna = akcent Windows 11)</param>
/// <param name="AccentFore">znacka na akcente vo vzhlade Windows 11 (prazdna = biela)</param>
internal readonly record struct CheckColors(
    Color Border, Color Box, Color Mark, Color Highlight, Color Disabled, Color Accent = default, Color AccentFore = default);

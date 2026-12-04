namespace ExControls;

/// <summary>
/// Farby combo boxu pre jeho aktualny stav (z <see cref="ExComboBoxStyle" /> prvku alebo bunky).
/// </summary>
/// <param name="Back">pozadie pola</param>
/// <param name="Border">ram pola</param>
/// <param name="Arrow">sipka</param>
/// <param name="ButtonBack">pozadie tlacidla so sipkou (vzhlady Windows 10 a 11 ho nepouzivaju - tlacidlo je cast pola)</param>
/// <param name="ButtonBorder">ram tlacidla so sipkou (vzhlady ho nepouzivaju)</param>
/// <param name="ButtonFirst">tlacidlo sa kresli pred ramom pola (vzhlady ho nepouzivaju)</param>
/// <param name="Accent">ram pod mysou a s fokusom, nadych pola pod mysou (prazdna = akcent Windows 11)</param>
/// <param name="Parent">pozadie pod prvkom (zaoblene rohy vo vzhlade Windows 11, zakazane pole)</param>
internal readonly record struct ComboColors(
    Color Back, Color Border, Color Arrow, Color ButtonBack, Color ButtonBorder, bool ButtonFirst, Color Accent = default, Color Parent = default);

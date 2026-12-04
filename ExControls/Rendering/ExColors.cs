namespace ExControls;

/// <summary>
/// Pocitanie farieb stavov z farieb prvku.
/// </summary>
internal static class ExColors
{
    /// <summary>
    /// Akcent prvkov Win32 vo Windows 11 (zaskrtnuty checkbox, spodna ciara pola s fokusom) - plati aj pri inej farbe
    /// zvyraznenia vo Windows.
    /// </summary>
    internal static readonly Color Windows11Accent = Color.FromArgb(0, 103, 192);

    /// <summary>
    /// Farba medzi dvomi farbami.
    /// </summary>
    /// <param name="from">vychodiskova farba</param>
    /// <param name="to">cielova farba</param>
    /// <param name="amount">0 = <paramref name="from" />, 1 = <paramref name="to" /></param>
    internal static Color Blend(Color from, Color to, double amount) => Color.FromArgb(
        Mix(from.R, to.R, amount), Mix(from.G, to.G, amount), Mix(from.B, to.B, amount));

    /// <summary>
    /// Farba posunuta od <paramref name="from" /> - opak <see cref="Blend" />, zlozky sa orezu na 0 az 255.
    /// </summary>
    /// <param name="color">vychodiskova farba</param>
    /// <param name="from">farba, od ktorej sa posuva</param>
    /// <param name="amount">podiel rozdielu farieb, o ktory sa posunie</param>
    internal static Color Away(Color color, Color from, double amount) => Color.FromArgb(
        Clamp(Mix(color.R, from.R, -amount)), Clamp(Mix(color.G, from.G, -amount)), Clamp(Mix(color.B, from.B, -amount)));

    /// <summary>
    /// Tmavsia farba: zlozky RGB nasobene <paramref name="factor" />.
    /// </summary>
    internal static Color Darken(Color color, double factor) => Color.FromArgb(
        (int)Math.Round(color.R * factor), (int)Math.Round(color.G * factor), (int)Math.Round(color.B * factor));

    /// <summary>
    /// Prazdna farba sa nahradi nahradnou.
    /// </summary>
    internal static Color Or(this Color color, Color fallback) => color.IsEmpty ? fallback : color;

    /// <summary>
    /// Kontrastny pomer dvoch farieb podla WCAG (1 = rovnaka svetlost, 21 = cierna a biela).
    /// </summary>
    internal static double Contrast(Color a, Color b)
    {
        var (la, lb) = (Luminance(a), Luminance(b));
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
    }

    /// <summary>
    /// Farba posunuta k <paramref name="toward" /> najmenej tolko, aby mala proti <paramref name="against" /> aspon
    /// kontrast <paramref name="ratio" />; farba s dostatocnym kontrastom ostava.
    /// </summary>
    internal static Color EnsureContrast(Color color, Color against, Color toward, double ratio)
    {
        if (Contrast(color, against) >= ratio)
            return color;

        for (var amount = 0.05; amount < 1; amount += 0.05)
        {
            var blended = Blend(color, toward, amount);
            if (Contrast(blended, against) >= ratio)
                return blended;
        }

        return toward;
    }

    private static double Luminance(Color color) =>
        0.2126 * Linear(color.R) + 0.7152 * Linear(color.G) + 0.0722 * Linear(color.B);

    private static double Linear(int channel)
    {
        var c = channel / 255.0;
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }

    private static int Mix(int from, int to, double amount) => (int)Math.Round(from + (to - from) * amount);

    private static int Clamp(int value) => Math.Min(Math.Max(value, 0), 255);
}

namespace ExControls;

/// <summary>
/// Stav prvku alebo jeho casti, podla ktoreho renderer vyberie farby a tvar.
/// </summary>
[Flags]
internal enum ExControlState
{
    /// <summary>Bezny stav.</summary>
    Normal = 0,

    /// <summary>Mys je nad prvkom.</summary>
    Hot = 1,

    /// <summary>Prvok je stlaceny (tlacidlo mysi alebo medzernik).</summary>
    Pressed = 2,

    /// <summary>Prvok ma fokus.</summary>
    Focused = 4,

    /// <summary>Prvok je zakazany.</summary>
    Disabled = 8,

    /// <summary>Predvolene tlacidlo okna (Enter).</summary>
    Default = 16
}

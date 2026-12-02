namespace ExControls.DocScreenshots;

/// <summary>
/// Snimka do dokumentacie: nazov suboru (bez pripony vzhladu) a vykreslenie sceny v danom vzhlade.
/// </summary>
/// <param name="Name">zaklad nazvu PNG (docs/images/controls/{Name}-{vzhlad}.png)</param>
/// <param name="Render">vytvori scenu, nastyluje ju a vrati jej snimku</param>
internal sealed record Scene(string Name, Func<DocStyle, Bitmap> Render);

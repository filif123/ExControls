namespace ExControls.DocScreenshots;

/// <summary>
/// Spracovanie sprav okien medzi krokmi - harness nema vlastnu slucku sprav.
/// </summary>
internal static class Pump
{
    public static void Events(int rounds = 6)
    {
        for (var i = 0; i < rounds; i++)
        {
            Application.DoEvents();
            Thread.Sleep(15);
        }
    }
}

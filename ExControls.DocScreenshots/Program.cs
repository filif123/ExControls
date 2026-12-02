using System.Drawing.Imaging;
using System.Globalization;

namespace ExControls.DocScreenshots;

/// <summary>
/// Generator snimok prvkov do dokumentacie.
/// </summary>
/// <remarks>
/// Pouzitie: <c>dotnet run --project ExControls.DocScreenshots [-- --only text] [--out priecinok]</c>.
/// <c>--only</c> nafoti len sceny, ktorych nazov obsahuje text; <c>--out</c> predvolene docs/images/controls v repozitari.
/// Okna sa zobrazia bez aktivacie; snimky maju rozmery podla skalovania obrazovky (do docs 100 % = 96 DPI).
/// </remarks>
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var only = Option(args, "--only");
        var output = Option(args, "--out") ?? Path.Combine(RepositoryRoot(), "docs", "images", "controls");

        // texty prvkov (mesiace, dni, format datumu) po anglicky ako cela dokumentacia
        var english = CultureInfo.GetCultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = english;
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = english;

        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        ThemeHandlers.Register();

        using (var screen = Graphics.FromHwnd(IntPtr.Zero))
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"DPI {screen.DpiX}, output {output}"));
        Directory.CreateDirectory(output);

        var count = 0;
        foreach (var scene in Scenes.All.Where(s => only is null || s.Name.Contains(only, StringComparison.OrdinalIgnoreCase)))
        {
            foreach (var style in DocStyle.All)
            {
                var file = Path.Combine(output, $"{scene.Name}-{style.Name}.png");
                using var shot = scene.Render(style);
                shot.Save(file, ImageFormat.Png);
                Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{Path.GetFileName(file)} {shot.Width}x{shot.Height}"));
                count++;
            }
        }

        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{count} screenshots"));
        return count > 0 ? 0 : 1;
    }

    private static string? Option(string[] args, string name)
    {
        var index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }

    // koren repozitara (priecinok s ExControls.slnx) nad vystupom programu
    private static string RepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "ExControls.slnx")))
                return dir.FullName;
        }

        throw new InvalidOperationException("ExControls.slnx was not found above the program.");
    }
}

using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ExControls.DocScreenshots;

/// <summary>
/// Snimka okna tak, ako ho ukazuje obrazovka - vratane titulku, bez neviditelnych okrajov a bez zaoblenych rohov.
/// PrintWindow (aj s PW_RENDERFULLCONTENT) vynechava casti prvkov kreslenych v OnPaint (prerusovana ciara ExLineSeparator,
/// polozky zoznamov), DrawToBitmap nakresli RichTextBox bez textu - preto kopia obrazovky; okna sceny su TopMost.
/// </summary>
internal static partial class WindowCapture
{
    private const int DwmwaExtendedFrameBounds = 9;
    private const int DwmwaWindowCornerPreference = 33;
    private const int DwmwcpDoNotRound = 1;

    public static Bitmap Capture(Form form)
    {
        var hwnd = form.Handle;
        var corner = DwmwcpDoNotRound;
        _ = DwmSetWindowAttribute(hwnd, DwmwaWindowCornerPreference, ref corner, sizeof(int));
        form.Update();
        Pump.Events();

        if (DwmGetWindowAttribute(hwnd, DwmwaExtendedFrameBounds, out var frame, Marshal.SizeOf<Rect>()) != 0)
            _ = GetWindowRect(hwnd, out frame);

        var shot = new Bitmap(frame.Width, frame.Height, PixelFormat.Format24bppRgb);
        using var g = Graphics.FromImage(shot);
        g.CopyFromScreen(frame.Left, frame.Top, 0, 0, shot.Size);
        return shot;
    }

    /// <summary>
    /// Okno zobrazene bez aktivacie nakresli aktivne zahlavie a ram (WM_NCACTIVATE) - harness neberie fokus.
    /// </summary>
    public static void ShowAsActive(Form form)
    {
        const int wmNcActivate = 0x0086;
        _ = SendMessage(form.Handle, wmNcActivate, 1, IntPtr.Zero);
        Pump.Events();
    }

    /// <summary>
    /// Pohyb mysi nad prvkom bez pohnutia skutocnym kurzorom (WM_MOUSEMOVE) - napr. vyber akcii v zozname Spat.
    /// </summary>
    public static void MouseMove(Control control, Point location)
    {
        const int wmMouseMove = 0x0200;
        _ = SendMessage(control.Handle, wmMouseMove, 0, (location.Y << 16) | (location.X & 0xFFFF));
        Pump.Events();
    }

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
    private static partial IntPtr SendMessage(IntPtr hwnd, int message, nint wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left, Top, Right, Bottom;
        public readonly int Width => Right - Left;
        public readonly int Height => Bottom - Top;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetWindowRect(IntPtr hwnd, out Rect rect);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out Rect value, int size);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}

namespace ExControls.Tests.Controls;

/// <summary>
/// Arrow of the button with a menu: a chevron like the arrow of the combo box (in the system look by the Windows version),
/// not a filled triangle.
/// </summary>
[STATestClass]
public class ExDropDownButtonTests
{
    [TestMethod]
    [DataRow(ExLook.System)]
    [DataRow(ExLook.Windows10)]
    [DataRow(ExLook.Windows11)]
    public void OnPaint_Sipka_LomenaCiaraPriPravomOkraji(ExLook look)
    {
        using var menu = new ContextMenuStrip();
        using var button = new ExDropDownButton
        {
            Look = look, DropDownMenu = menu, ArrowColor = Color.Red, BackColor = Color.White, Size = new Size(120, 26)
        };
        using var bitmap = new Bitmap(button.Width, button.Height);

        button.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));

        var red = new List<Point>();
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.R > 180 && pixel.G < 120 && pixel.B < 120)
                    red.Add(new Point(x, y));
            }
        }

        Assert.IsGreaterThan(0, red.Count, look.ToString());
        var left = red.Min(p => p.X);
        var right = red.Max(p => p.X);
        var top = red.Min(p => p.Y);
        Assert.IsGreaterThanOrEqualTo(button.Width - 21, left, look.ToString());
        // lomena ciara ma v hornom riadku len konce - plny trojuholnik by mal cely riadok
        Assert.DoesNotContain(new Point((left + right) / 2, top), red, look.ToString());
    }
}

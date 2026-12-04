using System.Drawing.Drawing2D;

namespace ExControls;

/// <summary>
/// Kreslenie casti Ex* prvkov podla vzhladu (<see cref="ExLook" />): prvok urci rozlozenie, stav a farby zo svojich
/// vlastnosti, renderer nakresli tvar. Pri <see cref="ExLook.System" /> kresli prvky Windows a renderer sa nepouziva.
/// </summary>
internal abstract class ExRenderer
{
    /// <summary>Vzhlad Windows 10.</summary>
    internal static ExRenderer Windows10 { get; } = new Windows10Renderer();

    /// <summary>Vzhlad Windows 11.</summary>
    internal static ExRenderer Windows11 { get; } = new Windows11Renderer();

    /// <summary>
    /// Renderer vzhladu; <see cref="ExLook.System" /> (prvok kresleny Windows) dostane renderer Windows 10.
    /// </summary>
    internal static ExRenderer For(ExLook look) => look == ExLook.Windows11 ? Windows11 : Windows10;

    /// <summary>
    /// Plocha tlacidla Win32 vo vzhlade pri svetlej teme Windows; nahradza systemovu farbu tlacidla (<see cref="Face" />).
    /// </summary>
    internal abstract Color NativeFace { get; }

    /// <summary>
    /// Plocha tlacidla (aj combo boxu na vyber): systemova farba tlacidla (<see cref="SystemColors.Control" />,
    /// <see cref="SystemColors.ButtonFace" />) znamena tlacidlo ako vo Windows - Windows 10 sive tmavsie ako panel, Windows 11
    /// takmer biele; ina farba ostava.
    /// </summary>
    internal Color Face(Color back) => IsSystemFace(back) ? NativeFace : back;

    /// <summary>
    /// Farba, z ktorej sa pocitaju stavy plochy tlacidla pod mysou a pri stlaceni (<see cref="Face" /> alebo ina farba vzhladu).
    /// </summary>
    internal virtual Color StateBase(Color back) => Face(back);

    /// <summary>
    /// Farba je systemova farba tlacidla - tlacidlo ma vzhlad Windows.
    /// </summary>
    protected static bool IsSystemFace(Color color) =>
        color.IsSystemColor && color.ToKnownColor() is KnownColor.Control or KnownColor.ButtonFace;

    /// <summary>
    /// Velkost stvorceka checkboxu.
    /// </summary>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    internal abstract Size GetCheckBoxSize(float scale);

    /// <summary>
    /// Nakresli stvorcek checkboxu so znackou.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="box">stvorcek</param>
    /// <param name="check">stav zaskrtnutia</param>
    /// <param name="state">stav prvku (mys, zakazany)</param>
    /// <param name="colors">farby prvku</param>
    internal abstract void DrawCheckBox(Graphics g, Rectangle box, CheckState check, ExControlState state, in CheckColors colors);

    /// <summary>
    /// Velkost kruhu radia.
    /// </summary>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    internal abstract Size GetRadioButtonSize(float scale);

    /// <summary>
    /// Nakresli kruh radia so znackou.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="box">ohranicenie kruhu</param>
    /// <param name="isChecked">radio je vybrane</param>
    /// <param name="state">stav prvku (mys, zakazany)</param>
    /// <param name="colors">farby prvku</param>
    internal abstract void DrawRadioButton(Graphics g, Rectangle box, bool isChecked, ExControlState state, in CheckColors colors);

    /// <summary>
    /// Nakresli ram boxu po okraji <paramref name="bounds" /> (neklientska oblast textoveho pola alebo zoznamu).
    /// </summary>
    /// <param name="g">kam kreslit (DC celeho okna)</param>
    /// <param name="bounds">cele okno prvku</param>
    /// <param name="thickness">hrubka ramu v pixeloch</param>
    /// <param name="state">stav prvku (mys, fokus, zakazany)</param>
    /// <param name="colors">farby prvku</param>
    internal abstract void DrawBoxFrame(Graphics g, Rectangle bounds, int thickness, ExControlState state, in BoxColors colors);

    /// <summary>
    /// Nakresli ram textoveho pola po okraji <paramref name="bounds" /> (neklientska oblast); bez zmeny ako
    /// <see cref="DrawBoxFrame" />.
    /// </summary>
    /// <param name="g">kam kreslit (DC celeho okna)</param>
    /// <param name="bounds">cele okno prvku</param>
    /// <param name="thickness">hrubka ramu v pixeloch</param>
    /// <param name="state">stav prvku (mys, fokus, zakazany)</param>
    /// <param name="colors">farby prvku</param>
    internal virtual void DrawEditFrame(Graphics g, Rectangle bounds, int thickness, ExControlState state, in BoxColors colors) =>
        DrawBoxFrame(g, bounds, thickness, state, colors);

    /// <summary>
    /// Nakresli vnutorny 1 px ram textoveho pola po okraji klientskej oblasti - tematicky Edit si tam kresli vlastny ram,
    /// prekryje sa farbou pozadia.
    /// </summary>
    /// <param name="g">kam kreslit (klientska oblast)</param>
    /// <param name="client">klientska oblast</param>
    /// <param name="state">stav prvku (mys, fokus, zakazany)</param>
    /// <param name="colors">farby prvku</param>
    internal virtual void DrawEditInnerFrame(Graphics g, Rectangle client, ExControlState state, in BoxColors colors)
    {
        using var pen = new Pen(colors.Back);
        g.DrawRectangle(pen, client.X, client.Y, client.Width - 1, client.Height - 1);
    }

    /// <summary>
    /// Nakresli pole combo boxu s tlacidlom so sipkou (bez textu, ten kresli prvok).
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">cele pole</param>
    /// <param name="button">tlacidlo so sipkou</param>
    /// <param name="state">stav prvku (mys, fokus, rozbaleny zoznam = stlaceny, zakazany)</param>
    /// <param name="editable">do pola sa pise (<see cref="ComboBoxStyle.DropDown" />)</param>
    /// <param name="colors">farby pre aktualny stav</param>
    internal abstract void DrawComboBox(Graphics g, Rectangle bounds, Rectangle button, ExControlState state, bool editable, in ComboColors colors);

    /// <summary>
    /// Vypln tlacidla v danom stave - tlacidlo ju nakresli samo (WinForms aj s textom a obrazkom).
    /// </summary>
    /// <param name="state">stav tlacidla</param>
    /// <param name="colors">farby tlacidla</param>
    internal abstract Color GetButtonFill(ExControlState state, in ButtonColors colors);

    /// <summary>
    /// Nakresli tvar tlacidla na uz vyplnene tlacidlo: okolie mimo tvaru pozadim rodica a okraj.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">cele tlacidlo</param>
    /// <param name="state">stav tlacidla</param>
    /// <param name="colors">farby tlacidla</param>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    internal abstract void DrawButtonFrame(Graphics g, Rectangle bounds, ExControlState state, in ButtonColors colors, float scale);

    /// <summary>
    /// Nakresli jedno tlacidlo spinu (NumericUpDown, DateTimePicker so sipkami) aj so sipkou.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">tlacidlo (horna alebo dolna polovica spinu)</param>
    /// <param name="up">horne tlacidlo so sipkou hore</param>
    /// <param name="state">stav tlacidla</param>
    /// <param name="colors">farby tlacidla (Parent = pozadie pod spinom)</param>
    /// <param name="arrow">farba sipky</param>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    internal abstract void DrawSpinButton(Graphics g, Rectangle bounds, bool up, ExControlState state, in ButtonColors colors, Color arrow, float scale);

    /// <summary>
    /// Nakresli tlacidlo so sipkou na rozbalenie vo vnutri pola (DateTimePicker).
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">tlacidlo</param>
    /// <param name="state">stav tlacidla</param>
    /// <param name="colors">farby tlacidla (Back = pozadie pola, Parent = pozadie pod prvkom)</param>
    /// <param name="arrow">farba sipky</param>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    internal abstract void DrawDropButton(Graphics g, Rectangle bounds, ExControlState state, in ButtonColors colors, Color arrow, float scale);

    /// <summary>
    /// Rozdeli spin na horne a dolne tlacidlo.
    /// </summary>
    /// <param name="bounds">cely spin</param>
    internal virtual (Rectangle Up, Rectangle Down) SplitSpin(Rectangle bounds)
    {
        var up = bounds with { Height = bounds.Height / 2 };
        return (up, bounds with { Y = up.Bottom, Height = bounds.Height - up.Height });
    }

    /// <summary>
    /// Nakresli ram pola s tlacidlami vo vnutri (NumericUpDown) po okraji <paramref name="bounds" />; vnutro nemeni.
    /// Tlacidla v samostatnom okne ho kreslia tiez (posunuty do svojich suradnic), aby zaoblene rohy prekryli ich rohy.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">cele pole</param>
    /// <param name="parent">pozadie pod prvkom (okolie zaoblenych rohov)</param>
    /// <param name="border">farba ramu</param>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    internal virtual void DrawFieldFrame(Graphics g, Rectangle bounds, Color parent, Color border, float scale) =>
        FillFrame(g, bounds, 1, border);

    /// <summary>
    /// Nakresli pole s tlacidlami vo vnutri (DateTimePicker) ako pole combo boxu na pisanie; tlacidla nakresli
    /// <paramref name="drawButtons" /> - pred ramom, aby zaoblene rohy prekryli ich rohy.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">cele pole</param>
    /// <param name="button">tlacidla vo vnutri pola</param>
    /// <param name="state">stav pola (mys, fokus, zakazane)</param>
    /// <param name="colors">farby pola</param>
    /// <param name="drawButtons">nakresli tlacidla</param>
    internal virtual void DrawPickerField(Graphics g, Rectangle bounds, Rectangle button, ExControlState state, in ComboColors colors,
        Action drawButtons)
    {
        DrawComboBox(g, bounds, button, state, true, colors);
        drawButtons();
    }

    /// <summary>
    /// Nakresli ram skupiny (GroupBox) s medzerou pre nadpis; rovnaky vo vzhladoch Windows 10 aj 11.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="frame">ram skupiny</param>
    /// <param name="caption">nadpis - ram cez neho nejde</param>
    /// <param name="pen">pero ramu</param>
    internal virtual void DrawGroupBox(Graphics g, Rectangle frame, Rectangle caption, Pen pen)
    {
        var clip = g.Clip;
        try
        {
            if (!caption.IsEmpty)
                g.ExcludeClip(caption);
            g.DrawRectangle(pen, frame.X, frame.Y, frame.Width - 1, frame.Height - 1);
        }
        finally
        {
            g.Clip = clip;
        }
    }

    /// <summary>
    /// Nakresli plochu karty (TabControl) s ramom; rovnaku vo vzhladoch Windows 10 aj 11.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">plocha karty vratane ramu</param>
    /// <param name="thickness">hrubka ramu</param>
    /// <param name="back">pozadie plochy</param>
    /// <param name="border">ram</param>
    internal virtual void DrawTabPane(Graphics g, Rectangle bounds, int thickness, Color back, Color border)
    {
        using (var brush = new SolidBrush(back))
            g.FillRectangle(brush, bounds);
        FillFrame(g, bounds, thickness, border);
    }

    /// <summary>
    /// Nakresli zalozku karty bez textu; vybrana zalozka nema okraj na strane plochy (spaja sa s nou).
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">zalozka</param>
    /// <param name="selected">vybrana zalozka</param>
    /// <param name="alignment">strana, na ktorej su zalozky</param>
    /// <param name="back">pozadie zalozky (pod mysou uz farba zvyraznenia)</param>
    /// <param name="border">okraj</param>
    internal virtual void DrawTab(Graphics g, Rectangle bounds, bool selected, TabAlignment alignment, Color back, Color border)
    {
        using (var brush = new SolidBrush(back))
            g.FillRectangle(brush, bounds);
        using var line = new SolidBrush(border);
        if (!selected || alignment != TabAlignment.Bottom)
            g.FillRectangle(line, bounds.X, bounds.Y, bounds.Width, 1);
        if (!selected || alignment != TabAlignment.Top)
            g.FillRectangle(line, bounds.X, bounds.Bottom - 1, bounds.Width, 1);
        if (!selected || alignment != TabAlignment.Right)
            g.FillRectangle(line, bounds.X, bounds.Y, 1, bounds.Height);
        if (!selected || alignment != TabAlignment.Left)
            g.FillRectangle(line, bounds.Right - 1, bounds.Y, 1, bounds.Height);
    }

    /// <summary>
    /// Nakresli do neklientskej oblasti okna prvku (ram okolo klientskej oblasti).
    /// </summary>
    /// <param name="control">prvok s vytvorenym oknom</param>
    /// <param name="paint">kreslenie: grafika okna a cele okno prvku</param>
    internal static void PaintNonClient(Control control, Action<Graphics, Rectangle> paint)
    {
        if (!control.IsHandleCreated)
            return;

        var hdc = Win32.GetWindowDC(control.Handle);
        if (hdc == IntPtr.Zero)
            return;
        try
        {
            using var g = Graphics.FromHdc(hdc);
            paint(g, new Rectangle(0, 0, control.Width, control.Height));
        }
        finally
        {
            _ = Win32.ReleaseDC(control.Handle, hdc);
        }
    }

    /// <summary>
    /// Vyplni ram danej hrubky po okraji obdlznika.
    /// </summary>
    protected static void FillFrame(Graphics g, Rectangle bounds, int thickness, Color color)
    {
        if (thickness <= 0)
            return;

        using var brush = new SolidBrush(color);
        g.FillRectangle(brush, bounds.X, bounds.Y, bounds.Width, thickness);
        g.FillRectangle(brush, bounds.X, bounds.Bottom - thickness, bounds.Width, thickness);
        g.FillRectangle(brush, bounds.X, bounds.Y + thickness, thickness, bounds.Height - 2 * thickness);
        g.FillRectangle(brush, bounds.Right - thickness, bounds.Y + thickness, thickness, bounds.Height - 2 * thickness);
    }

    /// <summary>
    /// Sipka combo boxu: tenka lomena ciara v strede obdlznika.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">tlacidlo so sipkou</param>
    /// <param name="color">farba sipky</param>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    /// <param name="halfWidth">polovica sirky pri 96 dpi</param>
    /// <param name="height">vyska pri 96 dpi</param>
    protected static void DrawChevron(Graphics g, Rectangle bounds, Color color, float scale, float halfWidth, float height)
    {
        using (new Smoothing(g))
        {
            var cx = bounds.X + bounds.Width / 2f;
            var top = bounds.Y + bounds.Height / 2f - height * scale * 4f / 9f;
            using var pen = new Pen(color, scale) { LineJoin = LineJoin.Miter };
            g.DrawLines(pen, [
                new PointF(cx - halfWidth * scale, top),
                new PointF(cx, top + height * scale),
                new PointF(cx + halfWidth * scale, top)
            ]);
        }
    }

    /// <summary>
    /// Sipka tlacidla s ponukou (<see cref="ExDropDownButton" />) ako sipka combo boxu vzhladu.
    /// </summary>
    /// <param name="g">kam kreslit</param>
    /// <param name="bounds">oblast sipky - sipka sa vystredi</param>
    /// <param name="color">farba sipky</param>
    /// <param name="scale">mierka DPI (1 pri 96 dpi)</param>
    internal virtual void DrawDropDownArrow(Graphics g, Rectangle bounds, Color color, float scale) =>
        DrawChevron(g, bounds, color, scale, 3.5f, 3.5f);

    /// <summary>
    /// Okraj textoveho pola: okraj z farieb prvku, ktory by sa na poli stratil (tmava tema), sa posunie k farbe textu, aby
    /// mal proti pozadiu pola kontrast aspon 2:1.
    /// </summary>
    protected static Color EditBorder(in BoxColors colors) =>
        colors.Back.IsEmpty || colors.Fore.IsEmpty ? colors.Border : ExColors.EnsureContrast(colors.Border, colors.Back, colors.Fore, 2.0);

    /// <summary>
    /// Plna trojuholnikova sipka spinu (7 × 3,5 px pri 96 dpi) v strede obdlznika.
    /// </summary>
    protected static void DrawSpinArrow(Graphics g, Rectangle bounds, bool up, Color color, float scale)
    {
        using (new Smoothing(g))
        {
            var cx = bounds.X + bounds.Width / 2f;
            var cy = bounds.Y + bounds.Height / 2f;
            var w = 3.5f * scale;
            var h = 1.75f * scale;
            var tip = up ? cy - h : cy + h;
            var baseLine = up ? cy + h : cy - h;
            using var brush = new SolidBrush(color);
            g.FillPolygon(brush, [new PointF(cx - w, baseLine), new PointF(cx + w, baseLine), new PointF(cx, tip)]);
        }
    }

    /// <summary>
    /// Zaobleny obdlznik (polomer sa zmensi, ak by sa nezmestil); zaoblit sa daju len horne alebo len dolne rohy.
    /// </summary>
    protected static GraphicsPath RoundedRectangle(RectangleF rect, float radius, bool top = true, bool bottom = true)
    {
        var path = new GraphicsPath();
        var r = Math.Min(Math.Max(radius, 0f), Math.Min(rect.Width, rect.Height) / 2f);
        if (r <= 0f || (!top && !bottom))
        {
            path.AddRectangle(rect);
            return path;
        }

        var d = 2 * r;
        if (top)
        {
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        }
        else
        {
            path.AddLine(rect.X, rect.Y, rect.Right, rect.Y);
        }

        if (bottom)
        {
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        }
        else
        {
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
        }

        path.CloseFigure();
        return path;
    }

    /// <summary>
    /// Vyrazny okraj (pole pod mysou, spodna ciara pola, ram pola combo boxu na pisanie): okraj posunuty k farbe textu.
    /// </summary>
    protected static Color StrongBorder(Color border, Color fore) => fore.IsEmpty ? border : ExColors.Blend(border, fore, 0.45);

    /// <summary>
    /// Rozmer pri 96 dpi prepocitany na mierku DPI.
    /// </summary>
    protected static int Scaled(int value, float scale) => (int)Math.Round(value * scale, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Vyhladene kreslenie s okrajmi pixelov na celych suradniciach (cela suradnica = okraj, +0,5 = stred pixelu), na konci
    /// vrati povodne nastavenie grafiky.
    /// </summary>
    protected readonly struct Smoothing : IDisposable
    {
        private readonly Graphics _g;
        private readonly SmoothingMode _smoothing;
        private readonly PixelOffsetMode _offset;

        public Smoothing(Graphics g)
        {
            _g = g;
            _smoothing = g.SmoothingMode;
            _offset = g.PixelOffsetMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
        }

        public void Dispose()
        {
            _g.SmoothingMode = _smoothing;
            _g.PixelOffsetMode = _offset;
        }
    }
}

using System.Drawing.Drawing2D;

namespace ExControls;

/// <summary>
/// Vzhlad Windows 11: kopia prvkov Win32 vo Windows 11 (tema aero) - zaoblene tlacidla s tmavsim spodnym okrajom,
/// checkboxy a radia vyplnene akcentom, textove pole so spodnou ciarou a combo box ako tlacidlo so sipkou. Farby stavov
/// sa pocitaju z farieb prvku rovnako ako vo Windows (svetla tema), takze tmava paleta ma rovnaky tvar aj spravanie.
/// Spin je dvojica zaoblenych tlacidiel, tlacidlo pola s datumom ako combo box na vyber. Zoznamy, skupiny a karty kresli
/// rovnako ako <see cref="Windows10Renderer" />.
/// </summary>
internal sealed class Windows11Renderer : Windows10Renderer
{
    // rozmery pri 96 dpi namerane z temy aero (DrawThemeBackground)
    private const int CheckSize = 13;
    private const float CheckRadius = 2.5f;
    private const float ButtonRadius = 4f;
    private const float ComboRadius = 2f;
    private const float SpinRadius = 2f;

    // tahy textoveho pola ako podiel farby textu na pozadi pola (namerane: na bielom poli s ciernym textom boky a vrch
    // ECECEC, spodna ciara 838383; zakazane pole na F0F0F0 ram ECECEC a vnutorna ciara FBFBFB)
    private const double EditStroke = 0.075;
    private const double EditStrongStroke = 0.485;
    private const double DisabledEditStroke = 0.017;
    private const double DisabledEditInner = 0.045;
    // namerane: ram combo boxu na pisanie a DateTimePickera na bielom poli s ciernym textom 8D8D8D
    private const double EditableComboStroke = 0.447;

    /// <inheritdoc />
    internal override Color NativeFace => Color.FromArgb(253, 253, 253);

    /// <inheritdoc />
    internal override Size GetCheckBoxSize(float scale) => new(Scaled(CheckSize, scale), Scaled(CheckSize, scale));

    /// <inheritdoc />
    internal override Size GetRadioButtonSize(float scale) => GetCheckBoxSize(scale);

    /// <inheritdoc />
    internal override void DrawCheckBox(Graphics g, Rectangle box, CheckState check, ExControlState state, in CheckColors colors)
    {
        var scale = box.Width / (float)CheckSize;
        using (new Smoothing(g))
        {
            if (check == CheckState.Unchecked)
            {
                using (var path = RoundedRectangle(new RectangleF(box.X, box.Y, box.Width, box.Height), CheckRadius * scale))
                using (var fill = new SolidBrush(UncheckedFill(state, colors)))
                    g.FillPath(fill, path);
                using (var path = RoundedRectangle(new RectangleF(box.X + 0.5f, box.Y + 0.5f, box.Width - 1, box.Height - 1), CheckRadius * scale - 0.5f))
                using (var border = new Pen(UncheckedBorder(state, colors)))
                    g.DrawPath(border, path);
                return;
            }

            using (var path = RoundedRectangle(new RectangleF(box.X, box.Y, box.Width, box.Height), CheckRadius * scale))
            using (var fill = new SolidBrush(CheckedFill(state, colors)))
                g.FillPath(fill, path);

            var mark = (state & ExControlState.Disabled) != 0 ? colors.Box : colors.AccentFore.Or(Color.White);
            using var pen = new Pen(mark, 1.3f * scale) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            if (check == CheckState.Checked)
            {
                g.DrawLines(pen, [
                    new PointF(box.X + 2.8f * scale, box.Y + 6.6f * scale),
                    new PointF(box.X + 5.2f * scale, box.Y + 8.9f * scale),
                    new PointF(box.X + 10.2f * scale, box.Y + 3.9f * scale)
                ]);
            }
            else
            {
                g.DrawLine(pen, box.X + 3.5f * scale, box.Y + box.Height / 2f, box.Right - 3.5f * scale, box.Y + box.Height / 2f);
            }
        }
    }

    /// <inheritdoc />
    internal override void DrawRadioButton(Graphics g, Rectangle box, bool isChecked, ExControlState state, in CheckColors colors)
    {
        var scale = box.Width / (float)CheckSize;
        using (new Smoothing(g))
        {
            if (!isChecked)
            {
                using (var fill = new SolidBrush(UncheckedFill(state, colors)))
                    g.FillEllipse(fill, box.X, box.Y, box.Width, box.Height);
                using (var border = new Pen(UncheckedBorder(state, colors)))
                    g.DrawEllipse(border, box.X + 0.5f, box.Y + 0.5f, box.Width - 1, box.Height - 1);
                return;
            }

            using (var fill = new SolidBrush(CheckedFill(state, colors)))
                g.FillEllipse(fill, box.X, box.Y, box.Width, box.Height);

            // bodka je pod mysou vacsia a pri stlaceni mensia
            var dot = ((state & ExControlState.Pressed) != 0 ? 5f : (state & ExControlState.Hot) != 0 ? 8f : 6f) * scale;
            var mark = (state & ExControlState.Disabled) != 0 ? colors.Box : colors.AccentFore.Or(Color.White);
            using var brush = new SolidBrush(mark);
            g.FillEllipse(brush, box.X + (box.Width - dot) / 2f, box.Y + (box.Height - dot) / 2f, dot, dot);
        }
    }

    /// <inheritdoc />
    internal override Color GetButtonFill(ExControlState state, in ButtonColors colors) =>
        (state & ExControlState.Disabled) != 0 ? ExColors.Blend(Face(colors.Back), colors.Parent, 0.3)
        : (state & ExControlState.Pressed) != 0 ? colors.PressedBack.Or(ExColors.Blend(StateBase(colors.Back), colors.Accent, 0.19))
        : (state & ExControlState.Hot) != 0 ? colors.HotBack.Or(ExColors.Blend(StateBase(colors.Back), colors.Accent, 0.11))
        : Face(colors.Back);

    /// <inheritdoc />
    internal override void DrawButtonFrame(Graphics g, Rectangle bounds, ExControlState state, in ButtonColors colors, float scale)
    {
        // tlacidlo Windows 11 je o 1 px mensie ako okno a ma zaoblene rohy
        var shape = Rectangle.Inflate(bounds, -1, -1);
        if (shape.Width <= 2 || shape.Height <= 2)
            return;

        Color border, bottom;
        if ((state & ExControlState.Disabled) != 0)
            border = bottom = ExColors.Blend(colors.Border, colors.Parent, 0.75);
        else if ((state & ExControlState.Pressed) != 0)
            border = bottom = colors.PressedBorder.Or(ExColors.Darken(colors.Accent, 0.7));
        else if ((state & ExControlState.Hot) != 0)
            border = bottom = colors.HotBorder.Or(colors.Accent);
        else if ((state & ExControlState.Default) != 0)
            border = bottom = colors.Accent;
        else if ((state & ExControlState.Focused) != 0 && !colors.FocusBorder.IsEmpty)
            border = bottom = colors.FocusBorder;
        else
            (border, bottom) = (colors.Border, ExColors.Darken(colors.Border, 0.9));
        if (border == colors.Accent)
            bottom = ExColors.Darken(colors.Accent, 0.9);

        DrawRoundedFrame(g, bounds, shape, ButtonRadius * scale, colors.Parent, border, bottom);
    }

    /// <inheritdoc />
    internal override void DrawEditFrame(Graphics g, Rectangle bounds, int thickness, ExControlState state, in BoxColors colors)
    {
        if (thickness <= 0)
            return;

        // ako vo Windows: tahy pola su farba textu slabo na pozadi pola, nie farba ramu - boky a vrch takmer nevidno, spodna
        // ciara je tmavsia; bez farieb pola (prvok ich nedal) ram z farieb prvku
        var strokes = !colors.Back.IsEmpty && !colors.Fore.IsEmpty;
        if ((state & ExControlState.Disabled) != 0)
        {
            // zakazane pole ma len slaby ram bez spodnej ciary
            FillFrame(g, bounds, thickness, strokes ? ExColors.Blend(colors.Back, colors.Fore, DisabledEditStroke) : colors.DisabledBorder);
            return;
        }

        // pri fokuse 2 px akcent - druhy riadok je v klientskej oblasti (pole bez neklientskeho ramu ho ma len tu, ExTextBox
        // ho kresli aj v DrawEditInnerFrame)
        FillFrame(g, bounds, thickness, strokes ? ExColors.Blend(colors.Back, colors.Fore, EditStroke) : colors.Border);
        var focused = (state & ExControlState.Focused) != 0;
        var bottom = focused ? colors.Accent.Or(ExColors.Windows11Accent)
            : strokes ? ExColors.Blend(colors.Back, colors.Fore, EditStrongStroke) : StrongBorder(colors.Border, colors.Fore);
        var height = focused ? thickness + 1 : thickness;
        using var brush = new SolidBrush(bottom);
        g.FillRectangle(brush, bounds.X, bounds.Bottom - height, bounds.Width, height);
    }

    /// <inheritdoc />
    internal override void DrawEditInnerFrame(Graphics g, Rectangle client, ExControlState state, in BoxColors colors)
    {
        if ((state & ExControlState.Disabled) != 0 && !colors.Back.IsEmpty && !colors.Fore.IsEmpty)
        {
            // zakazane pole ma pod slabym ramom svetlejsiu ciaru (dalej od farby textu nez pozadie)
            using var pen = new Pen(ExColors.Away(colors.Back, colors.Fore, DisabledEditInner));
            g.DrawRectangle(pen, client.X, client.Y, client.Width - 1, client.Height - 1);
            return;
        }

        base.DrawEditInnerFrame(g, client, state, colors);
        if ((state & (ExControlState.Focused | ExControlState.Disabled)) != ExControlState.Focused)
            return;

        // pole s fokusom ma 2 px akcentovu spodnu ciaru - druhy pixel je uz v klientskej oblasti
        using var brush = new SolidBrush(colors.Accent.Or(ExColors.Windows11Accent));
        g.FillRectangle(brush, client.X, client.Bottom - 1, client.Width, 1);
    }

    /// <inheritdoc />
    internal override void DrawComboBox(Graphics g, Rectangle bounds, Rectangle button, ExControlState state, bool editable, in ComboColors colors)
    {
        var (fill, border, bottom) = ComboFrameColors(state, editable, colors);
        var scale = bounds.Height / 23f;
        using (var back = new SolidBrush(fill))
            g.FillRectangle(back, bounds);
        DrawRoundedFrame(g, bounds, bounds, ComboRadius * Math.Max(1f, scale), colors.Parent.Or(colors.Back), border, bottom);
        var disabled = (state & ExControlState.Disabled) != 0;
        DrawChevron(g, button, disabled ? ExColors.Blend(colors.Arrow, fill, 0.6) : colors.Arrow, Math.Max(1f, scale), 4.5f, 4.5f);
    }

    /// <inheritdoc />
    internal override void DrawPickerField(Graphics g, Rectangle bounds, Rectangle button, ExControlState state, in ComboColors colors,
        Action drawButtons)
    {
        // pole ako combo box na pisanie, no zaoblene ako tlacidlo (Windows ho kresli takmer hranate)
        var (fill, border, bottom) = ComboFrameColors(state, true, colors);
        using (var back = new SolidBrush(fill))
            g.FillRectangle(back, bounds);
        drawButtons();
        DrawRoundedFrame(g, bounds, bounds, ButtonRadius * Math.Max(1f, bounds.Height / 23f), colors.Parent.Or(colors.Back), border, bottom);
    }

    /// <inheritdoc />
    internal override void DrawFieldFrame(Graphics g, Rectangle bounds, Color parent, Color border, float scale) =>
        DrawRoundedFrame(g, bounds, bounds, ButtonRadius * scale, parent, border, border);

    /// <inheritdoc />
    internal override (Rectangle Up, Rectangle Down) SplitSpin(Rectangle bounds)
    {
        // tlacidla rovnako vysoke ako vo Windows 11 - pri neparnej vyske ostane posledny riadok prazdny
        var height = bounds.Height / 2;
        return (bounds with { Height = height }, bounds with { Y = bounds.Y + height, Height = height });
    }

    // vypln, okraj a spodok combo boxu v danom stave
    private (Color Fill, Color Border, Color Bottom) ComboFrameColors(ExControlState state, bool editable, in ComboColors colors)
    {
        var accent = colors.Accent.Or(ExColors.Windows11Accent);
        var disabled = (state & ExControlState.Disabled) != 0;
        // combo box na vyber je tlacidlo so sipkou - plocha tlacidla
        var face = Face(colors.ButtonBack.Or(colors.Back));
        var stateBase = StateBase(colors.ButtonBack.Or(colors.Back));
        Color fill, border, bottom;
        if (editable)
        {
            // pole na pisanie: ram dookola tmavsi (ako vo Windows podiel farby sipky = textu pola), s fokusom akcent
            fill = colors.Back;
            border = disabled ? ExColors.Blend(colors.Border, colors.Parent, 0.75)
                : (state & ExControlState.Focused) != 0 ? accent
                : colors.Back.IsEmpty || colors.Arrow.IsEmpty ? StrongBorder(colors.Border, colors.Arrow)
                : ExColors.Blend(colors.Back, colors.Arrow, EditableComboStroke);
            bottom = border;
        }
        else if (disabled)
        {
            fill = face;
            border = bottom = ExColors.Blend(colors.Border, colors.Parent, 0.75);
        }
        else if ((state & ExControlState.Pressed) != 0)
        {
            fill = ExColors.Blend(stateBase, accent, 0.19);
            border = bottom = ExColors.Darken(accent, 0.8);
        }
        else if ((state & ExControlState.Hot) != 0)
        {
            fill = ExColors.Blend(stateBase, accent, 0.1);
            (border, bottom) = (accent, ExColors.Darken(accent, 0.9));
        }
        else
        {
            fill = face;
            (border, bottom) = (colors.Border, ExColors.Darken(colors.Border, 0.9));
        }

        return (fill, border, bottom);
    }

    /// <inheritdoc />
    internal override void DrawSpinButton(Graphics g, Rectangle bounds, bool up, ExControlState state, in ButtonColors colors, Color arrow, float scale)
    {
        // dvojica tlacidiel spinu je jeden zaobleny obdlznik o 1 px mensi ako spin, rozdeleny v strede; stlacene a zakazane
        // vyblednu k pozadiu (tak ich kresli Windows 11)
        Color fill, border, bottom, glyph;
        if ((state & (ExControlState.Disabled | ExControlState.Pressed)) != 0)
        {
            fill = ExColors.Blend(colors.Back, colors.Parent, 0.5);
            border = bottom = ExColors.Blend(colors.Border, colors.Parent, 0.6);
            glyph = ExColors.Blend(arrow, fill, (state & ExControlState.Disabled) != 0 ? 0.6 : 0.35);
        }
        else if ((state & ExControlState.Hot) != 0)
        {
            fill = ExColors.Blend(colors.Back, colors.Accent, 0.13);
            (border, bottom) = (colors.Accent, ExColors.Darken(colors.Accent, 0.9));
            glyph = arrow;
        }
        else
        {
            fill = colors.Back;
            (border, bottom) = (colors.Border, ExColors.Darken(colors.Border, 0.9));
            glyph = arrow;
        }

        var shape = up
            ? Rectangle.FromLTRB(bounds.X + 1, bounds.Y + 1, bounds.Right - 1, bounds.Bottom)
            : Rectangle.FromLTRB(bounds.X + 1, bounds.Y, bounds.Right - 1, bounds.Bottom - 1);
        using (var brush = new SolidBrush(fill))
            g.FillRectangle(brush, bounds);
        if (shape.Width > 2 && shape.Height > 2)
            DrawRoundedFrame(g, bounds, shape, SpinRadius * scale, colors.Parent, border, bottom, up, !up);
        DrawSpinArrow(g, shape, up, glyph, scale);
    }

    /// <inheritdoc />
    internal override void DrawDropButton(Graphics g, Rectangle bounds, ExControlState state, in ButtonColors colors, Color arrow, float scale)
    {
        // tlacidlo vo vnutri pola ako combo box na vyber: svetla vypln s tmavsim spodkom, pod mysou akcent
        Color fill, border, bottom;
        var disabled = (state & ExControlState.Disabled) != 0;
        if (disabled)
        {
            fill = ExColors.Blend(colors.Back, colors.Parent, 0.3);
            border = bottom = ExColors.Blend(colors.Border, colors.Parent, 0.75);
        }
        else if ((state & ExControlState.Pressed) != 0)
        {
            fill = ExColors.Blend(colors.Back, colors.Accent, 0.19);
            border = bottom = ExColors.Darken(colors.Accent, 0.8);
        }
        else if ((state & ExControlState.Hot) != 0)
        {
            fill = ExColors.Blend(colors.Back, colors.Accent, 0.1);
            (border, bottom) = (colors.Accent, ExColors.Darken(colors.Accent, 0.9));
        }
        else
        {
            fill = colors.Back;
            (border, bottom) = (colors.Border, ExColors.Darken(colors.Border, 0.9));
        }

        using (var brush = new SolidBrush(fill))
            g.FillRectangle(brush, bounds);
        DrawRoundedFrame(g, bounds, bounds, 0f, fill, border, bottom);
        DrawChevron(g, bounds, disabled ? ExColors.Blend(arrow, fill, 0.6) : arrow, scale, 3.5f, 3.5f);
    }

    /// <summary>
    /// Zaobleny ram tvaru <paramref name="shape" /> vo vnutri <paramref name="bounds" />: okolie tvaru sa vyplni pozadim
    /// rodica, okraj sa nakresli s vyhladenim, posledny riadok farbou <paramref name="bottom" />; zaoblit sa daju len horne
    /// alebo len dolne rohy (tlacidla spinu). Okolie aj okraj sa kreslia s vyhladenim a kazdy bod okraja raz, aby boli horne
    /// a dolne rohy rovnako zaoblene (Region bez vyhladenia zaokruhluje spodne a prave body inak ako horne a lave).
    /// </summary>
    private static void DrawRoundedFrame(Graphics g, Rectangle bounds, Rectangle shape, float radius, Color parent, Color border, Color bottom,
        bool roundTop = true, bool roundBottom = true)
    {
        using (new Smoothing(g))
        {
            using (var outside = new GraphicsPath(FillMode.Alternate))
            using (var brush = new SolidBrush(parent))
            {
                outside.AddRectangle(bounds);
                using var outer = RoundedRectangle(new RectangleF(shape.X, shape.Y, shape.Width, shape.Height), radius, roundTop, roundBottom);
                outside.AddPath(outer, false);
                g.FillPath(brush, outside);
            }

            using var line = RoundedRectangle(new RectangleF(shape.X + 0.5f, shape.Y + 0.5f, shape.Width - 1, shape.Height - 1), radius - 0.5f,
                roundTop, roundBottom);
            if (bottom == border)
            {
                using var pen = new Pen(border);
                g.DrawPath(pen, line);
                return;
            }

            var clip = g.Clip;
            try
            {
                var last = new Rectangle(shape.X, shape.Bottom - 1, shape.Width, 1);
                g.SetClip(last, CombineMode.Exclude);
                using (var pen = new Pen(border))
                    g.DrawPath(pen, line);
                g.Clip = clip;
                g.SetClip(last, CombineMode.Intersect);
                using (var pen = new Pen(bottom))
                    g.DrawPath(pen, line);
            }
            finally
            {
                g.Clip = clip;
                clip.Dispose();
            }
        }
    }

    /// <inheritdoc />
    internal override void DrawDropDownArrow(Graphics g, Rectangle bounds, Color color, float scale) =>
        DrawChevron(g, bounds, color, scale, 4f, 4f);

    // vypln nezaskrtnuteho stvorceka/kruhu: pod mysou a pri stlaceni sa posuva k farbe textu (svetla tema tmavsia, tmava svetlejsia)
    private static Color UncheckedFill(ExControlState state, in CheckColors colors) =>
        (state & ExControlState.Disabled) != 0 ? colors.Box
        : (state & ExControlState.Pressed) != 0 ? ExColors.Blend(colors.Box, colors.Mark, 0.09)
        : (state & ExControlState.Hot) != 0 ? ExColors.Blend(colors.Box, colors.Mark, 0.05)
        : colors.Box;

    // okraj nezaskrtnuteho: polopriehladna farba textu ako vo Windows 11 (okraj z temy je na checkbox prilis slaby)
    private static Color UncheckedBorder(ExControlState state, in CheckColors colors) =>
        (state & ExControlState.Disabled) != 0 ? ExColors.Blend(colors.Disabled, colors.Box, 0.5) : ExColors.Blend(colors.Mark, colors.Box, 0.5);

    // vypln zaskrtnuteho: akcent, pod mysou a pri stlaceni priehladnejsi (ako vo Windows 11), zakazany siva
    private static Color CheckedFill(ExControlState state, in CheckColors colors)
    {
        var accent = colors.Accent.Or(ExColors.Windows11Accent);
        return (state & ExControlState.Disabled) != 0 ? ExColors.Blend(colors.Disabled, colors.Box, 0.6)
            : (state & ExControlState.Pressed) != 0 ? ExColors.Blend(accent, colors.Box, 0.2)
            : (state & ExControlState.Hot) != 0 ? ExColors.Blend(accent, colors.Box, 0.1)
            : accent;
    }
}

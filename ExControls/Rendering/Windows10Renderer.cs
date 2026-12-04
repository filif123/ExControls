using System.Drawing.Drawing2D;

namespace ExControls;

/// <summary>
/// Vzhlad Windows 10: kopia prvkov Win32 vo Windows 10 (tema aero) - hranate tlacidla a polia, pod mysou okraj v akcente
/// a pozadie s jeho nadychom, predvolene tlacidlo s 2 px okrajom akcentu, checkbox a radio 13 px so znackou farby textu,
/// pole s fokusom s okrajom v akcente. Farby stavov sa pocitaju z farieb prvku rovnako ako vo Windows (svetla tema), takze
/// tmava paleta ma rovnaky tvar aj spravanie.
/// </summary>
internal class Windows10Renderer : ExRenderer
{
    // rozmery pri 96 dpi podla temy aero Windows 10
    private const int CheckSize = 13;

    /// <inheritdoc />
    internal override Color NativeFace => Color.FromArgb(225, 225, 225);

    /// <inheritdoc />
    /// <remarks>Tlacidlo Windows 10 ma pod mysou a pri stlaceni nadych akcentu na bielej, nie na svojej sivej ploche.</remarks>
    internal override Color StateBase(Color back) => IsSystemFace(back) ? Color.White : back;

    /// <inheritdoc />
    internal override Size GetCheckBoxSize(float scale) => new(Scaled(CheckSize, scale), Scaled(CheckSize, scale));

    /// <inheritdoc />
    internal override Size GetRadioButtonSize(float scale) => GetCheckBoxSize(scale);

    /// <inheritdoc />
    internal override void DrawCheckBox(Graphics g, Rectangle box, CheckState check, ExControlState state, in CheckColors colors)
    {
        var scale = box.Width / (float)CheckSize;
        var (fill, border, mark) = CheckStateColors(state, colors);
        using (var brush = new SolidBrush(fill))
            g.FillRectangle(brush, box);
        using (var pen = new Pen(border))
            g.DrawRectangle(pen, box.X, box.Y, box.Width - 1, box.Height - 1);

        switch (check)
        {
            case CheckState.Checked:
                using (new Smoothing(g))
                using (var pen = new Pen(mark, 1.5f * scale) { LineJoin = LineJoin.Miter })
                {
                    g.DrawLines(pen, [
                        new PointF(box.X + 2.6f * scale, box.Y + 6.4f * scale),
                        new PointF(box.X + 5.2f * scale, box.Y + 9f * scale),
                        new PointF(box.X + 10.4f * scale, box.Y + 3.8f * scale)
                    ]);
                }

                break;
            case CheckState.Indeterminate:
                // stav Niektore: plny stvorcek vo vnutri
                var inset = Scaled(3, scale);
                using (var brush = new SolidBrush(mark))
                    g.FillRectangle(brush, box.X + inset, box.Y + inset, box.Width - 2 * inset, box.Height - 2 * inset);
                break;
        }
    }

    /// <inheritdoc />
    internal override void DrawRadioButton(Graphics g, Rectangle box, bool isChecked, ExControlState state, in CheckColors colors)
    {
        var scale = box.Width / (float)CheckSize;
        var (fill, border, mark) = CheckStateColors(state, colors);
        using (new Smoothing(g))
        {
            using (var brush = new SolidBrush(fill))
                g.FillEllipse(brush, box.X, box.Y, box.Width, box.Height);
            using (var pen = new Pen(border))
                g.DrawEllipse(pen, box.X + 0.5f, box.Y + 0.5f, box.Width - 1, box.Height - 1);
            if (!isChecked)
                return;

            var dot = 7f * scale;
            using var dotBrush = new SolidBrush(mark);
            g.FillEllipse(dotBrush, box.X + (box.Width - dot) / 2f, box.Y + (box.Height - dot) / 2f, dot, dot);
        }
    }

    /// <inheritdoc />
    internal override void DrawBoxFrame(Graphics g, Rectangle bounds, int thickness, ExControlState state, in BoxColors colors)
    {
        var color = (state & ExControlState.Disabled) != 0 ? colors.DisabledBorder
            : (state & (ExControlState.Hot | ExControlState.Focused)) != 0 ? colors.Highlight
            : colors.Border;
        FillFrame(g, bounds, thickness, color);
    }

    /// <inheritdoc />
    internal override void DrawEditFrame(Graphics g, Rectangle bounds, int thickness, ExControlState state, in BoxColors colors)
    {
        // pole Windows 10: ram pod mysou tmavsi, s fokusom v akcente; zakazane svetlejsie (ram zakazaneho z temy byva farby
        // panela - pole by zmizlo)
        var color = (state & ExControlState.Disabled) != 0
            ? colors.Back.IsEmpty ? colors.DisabledBorder : ExColors.Blend(colors.Border, colors.Back, 0.5)
            : (state & ExControlState.Focused) != 0 ? colors.Accent.Or(colors.Highlight)
            : (state & ExControlState.Hot) != 0 ? StrongBorder(colors.Border, colors.Fore)
            : EditBorder(colors);
        FillFrame(g, bounds, thickness, color);
    }

    /// <inheritdoc />
    internal override void DrawComboBox(Graphics g, Rectangle bounds, Rectangle button, ExControlState state, bool editable, in ComboColors colors)
    {
        var accent = colors.Accent.Or(ExColors.Windows11Accent);
        var parent = colors.Parent.Or(colors.Back);
        var disabled = (state & ExControlState.Disabled) != 0;
        var pressed = (state & ExControlState.Pressed) != 0;
        var hot = (state & ExControlState.Hot) != 0;
        // combo box na vyber je tlacidlo so sipkou - plocha tlacidla
        var face = Face(colors.ButtonBack.Or(colors.Back));
        var stateBase = StateBase(colors.ButtonBack.Or(colors.Back));
        Color fill, border;
        if (editable)
        {
            // pole na pisanie ako textove pole, tlacidlo sa ukaze az pod mysou
            fill = colors.Back;
            border = disabled ? ExColors.Blend(colors.Border, parent, 0.5)
                : (state & ExControlState.Focused) != 0 ? accent
                : hot ? StrongBorder(colors.Border, colors.Arrow)
                : colors.Border;
        }
        else if (disabled)
        {
            fill = ExColors.Blend(face, parent, 0.3);
            border = ExColors.Blend(colors.Border, parent, 0.5);
        }
        else if (pressed)
        {
            fill = ExColors.Blend(stateBase, accent, 0.2);
            border = ExColors.Darken(accent, 0.7);
        }
        else if (hot)
        {
            fill = ExColors.Blend(stateBase, accent, 0.1);
            border = accent;
        }
        else
        {
            fill = face;
            border = colors.Border;
        }

        using (var back = new SolidBrush(fill))
            g.FillRectangle(back, bounds);
        FillFrame(g, bounds, 1, border);

        var scale = Math.Max(1f, bounds.Height / 23f);
        if (editable && !disabled && (hot || pressed))
        {
            var box = Rectangle.FromLTRB(button.X, bounds.Y + 1, bounds.Right - 1, bounds.Bottom - 1);
            using (var brush = new SolidBrush(ExColors.Blend(colors.Back, accent, pressed ? 0.2 : 0.1)))
                g.FillRectangle(brush, box);
            FillFrame(g, box, 1, pressed ? ExColors.Darken(accent, 0.7) : accent);
        }

        DrawChevron(g, button, disabled ? ExColors.Blend(colors.Arrow, fill, 0.6) : colors.Arrow, scale, 3.5f, 3.5f);
    }

    /// <inheritdoc />
    internal override Color GetButtonFill(ExControlState state, in ButtonColors colors) =>
        (state & ExControlState.Disabled) != 0 ? ExColors.Blend(Face(colors.Back), colors.Parent, 0.3)
        : (state & ExControlState.Pressed) != 0 ? colors.PressedBack.Or(ExColors.Blend(StateBase(colors.Back), colors.Accent, 0.2))
        : (state & ExControlState.Hot) != 0 ? colors.HotBack.Or(ExColors.Blend(StateBase(colors.Back), colors.Accent, 0.1))
        : Face(colors.Back);

    /// <inheritdoc />
    internal override void DrawButtonFrame(Graphics g, Rectangle bounds, ExControlState state, in ButtonColors colors, float scale)
    {
        var thickness = colors.BorderSize;
        if (thickness <= 0)
            return;

        Color border;
        if ((state & ExControlState.Disabled) != 0)
        {
            border = ExColors.Blend(colors.Border, colors.Parent, 0.5);
        }
        else if ((state & ExControlState.Pressed) != 0)
        {
            border = colors.PressedBorder.Or(ExColors.Darken(colors.Accent, 0.7));
        }
        else if ((state & ExControlState.Hot) != 0)
        {
            border = colors.HotBorder.Or(colors.Accent);
        }
        else if ((state & ExControlState.Default) != 0)
        {
            // predvolene tlacidlo (Enter) ma hrubsi okraj v akcente
            border = colors.Accent;
            thickness++;
        }
        else
        {
            border = (state & ExControlState.Focused) != 0 ? colors.FocusBorder.Or(colors.Border) : colors.Border;
        }

        FillFrame(g, bounds, thickness, border);
    }

    /// <inheritdoc />
    internal override void DrawSpinButton(Graphics g, Rectangle bounds, bool up, ExControlState state, in ButtonColors colors, Color arrow, float scale)
    {
        var fill = GetButtonFill(state, colors);
        var border = (state & ExControlState.Disabled) != 0 ? ExColors.Blend(colors.Border, colors.Parent, 0.5)
            : (state & ExControlState.Pressed) != 0 ? ExColors.Darken(colors.Accent, 0.7)
            : (state & ExControlState.Hot) != 0 ? colors.Accent
            : colors.Border;
        using (var brush = new SolidBrush(fill))
            g.FillRectangle(brush, bounds);
        FillFrame(g, bounds, 1, border);
        DrawSpinArrow(g, bounds, up, (state & ExControlState.Disabled) != 0 ? ExColors.Blend(arrow, fill, 0.6) : arrow, scale);
    }

    /// <inheritdoc />
    internal override void DrawDropButton(Graphics g, Rectangle bounds, ExControlState state, in ButtonColors colors, Color arrow, float scale)
    {
        // tlacidlo je cast pola - ako tlacidlo sa ukaze az pod mysou alebo pri stlaceni
        var disabled = (state & ExControlState.Disabled) != 0;
        var active = !disabled && (state & (ExControlState.Hot | ExControlState.Pressed)) != 0;
        var fill = active ? GetButtonFill(state, colors) : colors.Back;
        using (var brush = new SolidBrush(fill))
            g.FillRectangle(brush, bounds);
        if (active)
            FillFrame(g, bounds, 1, (state & ExControlState.Pressed) != 0 ? ExColors.Darken(colors.Accent, 0.7) : colors.Accent);
        DrawChevron(g, bounds, disabled ? ExColors.Blend(arrow, fill, 0.6) : arrow, scale, 3.5f, 3.5f);
    }

    /// <summary>
    /// Vypln, okraj a znacka checkboxu alebo radia: pod mysou okraj a znacka v akcente, pri stlaceni tmavsi akcent a vypln
    /// s jeho nadychom, zakazany svoju farbu.
    /// </summary>
    private static (Color Fill, Color Border, Color Mark) CheckStateColors(ExControlState state, in CheckColors colors)
    {
        var accent = colors.Accent.Or(colors.Highlight);
        if ((state & ExControlState.Disabled) != 0)
            return (colors.Box, colors.Disabled, colors.Disabled);
        if ((state & ExControlState.Pressed) != 0)
        {
            var pressed = ExColors.Darken(accent, 0.7);
            return (ExColors.Blend(colors.Box, accent, 0.2), pressed, pressed);
        }

        return (state & ExControlState.Hot) != 0 ? (colors.Box, accent, accent) : (colors.Box, colors.Border, colors.Mark);
    }
}

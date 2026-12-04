namespace ExControls.DocScreenshots;

/// <summary>
/// Obsluhy temy pre standardne prvky WinForms v scenach (popis, tabulka, panel nastrojov, panel) - Ex* prvky sa stylu
/// samy (<see cref="IThemeable" />). Rovnake ako ukazky v clanku Themes.
/// </summary>
internal static class ThemeHandlers
{
    public static void Register()
    {
        ExThemer.Register<Label>(ApplyLabel);
        ExThemer.Register<DataGridView>(ApplyDataGridView);
        ExThemer.Register<ToolStrip>(ApplyToolStrip);
        ExThemer.Register<Panel>((panel, theme) =>
        {
            ExThemer.Apply(panel.Controls, theme);
            ExThemer.KeepDefaults(panel, theme, nameof(panel.BackColor), nameof(panel.ForeColor));
            if (theme.Look == ExLook.System)
                return;

            panel.BackColor = theme.PanelBackColor;
            panel.ForeColor = theme.PanelForeColor;
        });
    }

    // standardny Label - zakazany text si pocita zo svojho pozadia (snimka ExLabel ukazuje rozdiel)
    private static void ApplyLabel(Label label, ExTheme theme)
    {
        ExThemer.KeepDefaults(label, theme, nameof(label.ForeColor));
        if (theme.Look != ExLook.System)
            label.ForeColor = theme.LabelForeColor;
    }

    private static void ApplyToolStrip(ToolStrip strip, ExTheme theme)
    {
        ExThemer.KeepDefaults(strip, theme, nameof(strip.BackColor), nameof(strip.ForeColor), nameof(strip.Renderer));
        foreach (ToolStripItem item in strip.Items)
        {
            if (item is IThemeable themeable)
                themeable.ApplyTheme(theme);
            // rozbalovaci zoznam akcii Spat/Znovu nie je prvok formulara - tema ho najde len cez tlacidlo
            if (item is ToolStripDropDownItem { DropDown: IThemeable dropDown })
                dropDown.ApplyTheme(theme);
            ExThemer.KeepDefaults(item, theme, nameof(item.ForeColor));
            if (theme.Look != ExLook.System)
                item.ForeColor = theme.PanelForeColor;
        }

        if (theme.Look == ExLook.System)
            return;

        strip.BackColor = theme.PanelBackColor;
        strip.ForeColor = theme.PanelForeColor;
        strip.Renderer = new ToolStripProfessionalRenderer(new ThemeColorTable(theme)) { RoundedEdges = false };
    }

    private static void ApplyDataGridView(DataGridView grid, ExTheme theme)
    {
        var header = grid.ColumnHeadersDefaultCellStyle;
        var cells = grid.DefaultCellStyle;
        ExThemer.KeepDefaults(grid, theme, nameof(grid.BackgroundColor), nameof(grid.GridColor), nameof(grid.BorderStyle),
            nameof(grid.ColumnHeadersBorderStyle), nameof(grid.EnableHeadersVisualStyles));
        ExThemer.KeepDefaults(header, theme, nameof(header.BackColor), nameof(header.ForeColor));
        ExThemer.KeepDefaults(cells, theme, nameof(cells.BackColor), nameof(cells.ForeColor), nameof(cells.SelectionBackColor),
            nameof(cells.SelectionForeColor));

        // stlpce s Ex* bunkami sa nastyluju samy
        foreach (var column in grid.Columns.OfType<IThemeable>())
            column.ApplyTheme(theme);
        if (theme.Look == ExLook.System)
            return;

        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = theme.BoxBackColor;
        grid.GridColor = theme.BorderColor;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        header.BackColor = theme.ButtonBackColor;
        header.ForeColor = theme.ButtonForeColor;
        cells.BackColor = theme.BoxBackColor;
        cells.ForeColor = theme.BoxForeColor;
        cells.SelectionBackColor = theme.HighlightBackColor;
        cells.SelectionForeColor = theme.HighlightForeColor;
        grid.SetBorderColor(theme.BorderColor);
    }
}

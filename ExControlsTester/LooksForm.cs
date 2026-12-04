using System.Reflection;

namespace ExControls.Test;

/// <summary>
/// Vzhlady prvkov (Okno → Vzhľady prvkov…): vlavo prvky kreslene Windows, vpravo tie iste prvky vo zvolenom vzhlade a
/// palete. So systemovymi farbami ma vzhlad aktualnych Windows vyzerat rovnako ako lava strana.
/// </summary>
public sealed class LooksForm : Form
{
    private static readonly string[] LookNames = ["Systémový", "Windows 10", "Windows 11"];
    private static readonly string[] PaletteNames = ["Systémové farby", "Svetlá", "Tmavá"];

    private readonly ToolStripComboBox _look = new() { DropDownStyle = ComboBoxStyle.DropDownList, AutoSize = false, Width = 120 };
    private readonly ToolStripComboBox _palette = new() { DropDownStyle = ComboBoxStyle.DropDownList, AutoSize = false, Width = 130 };
    private readonly ExTableLayoutPanel _sample;

    public LooksForm()
    {
        Text = "ExControls – vzhľady prvkov";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1240, 700);

        _look.Items.AddRange(LookNames);
        _look.SelectedIndex = (int)ExTools.WindowsLook;
        _palette.Items.AddRange(PaletteNames);
        _palette.SelectedIndex = 0;
        _look.SelectedIndexChanged += (_, _) => ApplySample();
        _palette.SelectedIndexChanged += (_, _) => ApplySample();

        var strip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        strip.Items.AddRange([
            new ToolStripLabel("Vzhľad vpravo:"), _look, new ToolStripSeparator(), new ToolStripLabel("Paleta:"), _palette
        ]);

        var columns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        columns.Controls.Add(Samples("Kreslí Windows"), 0, 0);
        _sample = Samples("Zvolený vzhľad");
        columns.Controls.Add(_sample, 1, 0);

        Controls.Add(columns);
        Controls.Add(strip);
        ApplySample();
    }

    private void ApplySample()
    {
        var palette = _palette.SelectedIndex switch
        {
            1 => TesterTheme.Light,
            2 => TesterTheme.Dark,
            _ => new ExTheme()
        };
        var theme = Copy(palette);
        theme.Look = (ExLook)_look.SelectedIndex;
        ExThemer.Apply(_sample, theme);
    }

    // kopia palety s inym vzhladom (zdielane temy testera sa nemenia)
    private static ExTheme Copy(ExTheme source)
    {
        var copy = new ExTheme();
        foreach (var property in typeof(ExTheme).GetProperties())
        {
            if (property is { CanRead: true, CanWrite: true } && property.GetCustomAttribute<ObsoleteAttribute>() is null)
                property.SetValue(copy, property.GetValue(source));
        }

        return copy;
    }

    // ukazky prvkov v roznych stavoch (rovnake na oboch stranach)
    private static ExTableLayoutPanel Samples(string title)
    {
        var panel = new ExTableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(8),
            GrowStyle = TableLayoutPanelGrowStyle.AddRows
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        panel.Controls.Add(new ExLabel { Text = title, AutoSize = true, Font = new Font(SystemFonts.MessageBoxFont!, FontStyle.Bold) });
        panel.SetColumnSpan(panel.Controls[0], 2);

        var save = new ExButton { Text = "Uložiť", Width = 88, Height = 27 };
        save.NotifyDefault(true);
        AddRow(panel, "Tlačidlá", save, new ExButton { Text = "Zrušiť", Width = 88, Height = 27 },
            new ExButton { Text = "Zakázané", Width = 88, Height = 27, Enabled = false });

        AddRow(panel, "Checkboxy",
            new ExCheckBox { Text = "Zalamovať", AutoSize = true },
            new ExCheckBox { Text = "Čísla riadkov", AutoSize = true, Checked = true },
            new ExCheckBox { Text = "Niektoré", AutoSize = true, CheckState = CheckState.Indeterminate, ThreeState = true },
            new ExCheckBox { Text = "Len na čítanie", AutoSize = true, Checked = true, Enabled = false });

        AddRow(panel, "Rádiá",
            new ExRadioButton { Text = "Svetlá", AutoSize = true, Checked = true },
            new ExRadioButton { Text = "Tmavá", AutoSize = true },
            new ExRadioButton { Text = "Podľa Windows", AutoSize = true, Enabled = false });

        AddRow(panel, "Textové polia",
            new ExTextBox { Text = "Ahoj, svet", Width = 120 },
            new ExTextBox { HintText = "Hľadať…", Width = 120 },
            new ExTextBox { Text = "Zakázané", Width = 120, Enabled = false },
            new ExMaskedTextBox { Mask = "00:00", Text = "1230", Width = 60 });

        var list = new ExComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
        list.Items.AddRange(["Stredné", "Malé", "Veľké"]);
        list.SelectedIndex = 0;
        var edit = new ExComboBox { Width = 120, Text = "Segoe UI" };
        edit.Items.AddRange(["Segoe UI", "Consolas"]);
        var disabled = new ExComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120, Enabled = false };
        disabled.Items.Add("Zakázané");
        disabled.SelectedIndex = 0;
        AddRow(panel, "Combo boxy", list, edit, disabled);

        AddRow(panel, "Čísla a dátum",
            new ExNumericUpDown { Value = 42, Width = 70 },
            new ExNumericUpDown { Value = 10, Width = 70, Enabled = false },
            new ExDateTimePicker { Width = 170 });

        var listBox = new ExListBox { Width = 120, Height = 60, IntegralHeight = false };
        listBox.Items.AddRange(["Prvý", "Druhý", "Tretí"]);
        listBox.SelectedIndex = 1;
        var checkedList = new ExCheckedListBox { Width = 140, Height = 60, IntegralHeight = false };
        checkedList.Items.AddRange(["Zobraziť", "Uložiť", "Tlačiť"]);
        checkedList.SetItemChecked(0, true);
        checkedList.SetItemCheckState(2, CheckState.Indeterminate);
        AddRow(panel, "Zoznamy", listBox, checkedList);

        var group = new ExGroupBox { Text = "Editor", Width = 150, Height = 70 };
        group.Controls.Add(new ExCheckBox { Text = "Zalamovať", AutoSize = true, Location = new Point(10, 22), Checked = true });
        var tabs = new ExTabControl { Width = 200, Height = 70 };
        tabs.TabPages.Add("Všeobecné");
        tabs.TabPages.Add("Farby");
        AddRow(panel, "Skupiny", group, tabs);

        // posledny riadok tabulky dostane zvysne miesto - prazdny, aby sa popisy riadkov neposuvali
        panel.Controls.Add(new Panel { Size = Size.Empty, Margin = Padding.Empty });

        return panel;
    }

    private static void AddRow(ExTableLayoutPanel panel, string name, params Control[] controls)
    {
        var row = new ExTableLayoutPanel
        {
            AutoSize = true, ColumnCount = controls.Length, RowCount = 1, Margin = new Padding(0, 2, 0, 2),
            GrowStyle = TableLayoutPanelGrowStyle.AddColumns
        };
        for (var i = 0; i < controls.Length; i++)
        {
            controls[i].Margin = new Padding(3, 3, 6, 3);
            controls[i].Anchor = AnchorStyles.Left;
            row.Controls.Add(controls[i], i, 0);
        }

        panel.Controls.Add(new ExLabel { Text = name, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 12, 3) });
        panel.Controls.Add(row);
    }
}

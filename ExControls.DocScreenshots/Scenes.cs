using System.ComponentModel;
using System.Drawing.Drawing2D;
using ExControls.Providers;

namespace ExControls.DocScreenshots;

/// <summary>
/// Sceny snimok: kazda ukaze prvok v typickych stavoch (zaskrtnuty, vybrany, zakazany) - rovnako vo vsetkych vzhladoch.
/// </summary>
internal static class Scenes
{
    // pevny datum: kalendar a vyber datumu vyzeraju rovnako pri kazdom spusteni
    private static readonly DateTime Today = new(2026, 10, 14, 14, 30, 0, DateTimeKind.Local);

    public static IReadOnlyList<Scene> All { get; } =
    [
        new("looks", Looks),
        Hosted("button", 316, 55, Button),
        Hosted("check-box", 330, 118, CheckBox),
        Hosted("checked-list-box", 224, 124, CheckedListBox),
        Hosted("combo-box", 398, 52, ComboBox),
        Hosted("text-box", 376, 114, TextBox),
        Hosted("masked-text-box", 328, 52, MaskedTextBox),
        Hosted("rich-text-box", 324, 114, RichTextBox),
        Hosted("numeric-up-down", 288, 52, NumericUpDown),
        Hosted("list-box", 396, 124, ListBox),
        Hosted("label", 300, 62, Label),
        Hosted("group-box", 376, 112, GroupBox),
        Hosted("line-separator", 320, 70, LineSeparator),
        Hosted("tab-control", 354, 144, TabControl),
        Hosted("table-layout-panel", 324, 108, TableLayoutPanel),
        Hosted("tree-view", 244, 174, TreeView),
        Hosted("property-grid", 324, 304, PropertyGrid),
        Hosted("calendar", 0, 0, Calendar),
        Hosted("date-time-picker", 264, 108, DateTimePicker),
        Hosted("color-selector", 228, 52, ColorSelector),
        Hosted("data-grid-view", 354, 124, DataGridView),
        Hosted("options-view", 600, 320, OptionsView),
        Hosted("dock-manager", 680, 400, DockManager),
        Hosted("undo-redo", 360, 300, UndoRedo, ShowUndoList),
        new("message-box", MessageBox),
        new("form", FormWithTitleBar)
    ];

    /// <summary>
    /// Scena na okne bez okraja velkosti klientskej plochy (0 = velkost nastavi scena).
    /// </summary>
    private static Scene Hosted(string name, int width, int height, Action<HostForm> build, Action<HostForm>? shown = null) =>
        new(name, style =>
        {
            using var form = new HostForm(new Size(width, height));
            build(form);
            ApplyStyle(form, style);
            form.Show();
            Pump.Events(10);
            shown?.Invoke(form);
            return WindowCapture.Capture(form);
        });

    /// <summary>
    /// Tema prvkom formulara a farby samotneho formulara (ako v clanku Getting started).
    /// </summary>
    private static void ApplyStyle(Form form, DocStyle style)
    {
        var theme = style.Theme;
        ExThemer.Apply(form.Controls, theme);
        form.BackColor = theme.Look == ExLook.System ? SystemColors.Control : theme.PanelBackColor;
        form.ForeColor = theme.Look == ExLook.System ? SystemColors.ControlText : theme.PanelForeColor;
        if (form is ExForm exForm)
            exForm.DarkTitleBar = style.IsDark;
    }

    private static T Add<T>(Control parent, T control, int x, int y, int width = 0, int height = 0) where T : Control
    {
        control.Location = new Point(x, y);
        if (width > 0)
            control.Width = width;
        if (height > 0)
            control.Height = height;
        parent.Controls.Add(control);
        return control;
    }

    /// <summary>
    /// Vzhlady Windows 10 a Windows 11 pod sebou v palete snimky; pri systemovej snimke s predvolenymi farbami ExTheme
    /// (systemove farby), v ktorych vyzeraju ako prvky Windows.
    /// </summary>
    private static Bitmap Looks(DocStyle style)
    {
        var theme = style.Theme.Look == ExLook.System ? new ExTheme() : style.Theme;
        using var form = new HostForm(new Size(628, 98));
        var rows = new[] { (Look: ExLook.Windows10, Name: "Windows 10", Y: 12), (Look: ExLook.Windows11, Name: "Windows 11", Y: 56) };
        var looks = new List<(Control Control, ExLook Look)>();
        foreach (var row in rows)
        {
            var controls = new List<Control>
            {
                Add(form, new ExLabel { Text = row.Name, AutoSize = true }, 12, row.Y + 6),
                Add(form, new ExButton { Text = "OK", Size = new Size(88, 27) }, 96, row.Y),
                Add(form, new ExButton { Text = "Cancel", Size = new Size(88, 27) }, 192, row.Y),
                Add(form, new ExCheckBox { Text = "Bold", Checked = true, AutoSize = true }, 294, row.Y + 5),
                Add(form, new ExRadioButton { Text = "Large", Checked = true, AutoSize = true }, 360, row.Y + 5),
                Add(form, new ExTextBox { Text = "Hello" }, 432, row.Y + 2, 84)
            };
            var combo = Add(form, new ExComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 528, row.Y + 2, 88);
            combo.Items.AddRange(["Medium", "Large"]);
            combo.SelectedIndex = 0;
            controls.Add(combo);
            ((ExButton)controls[1]).NotifyDefault(true);
            looks.AddRange(controls.Select(control => (control, row.Look)));
        }

        ExThemer.Apply(form.Controls, theme);
        // tema da vsetkym prvkom svoj vzhlad - riadok dostane svoj az po nej, farby z temy ostanu
        foreach (var (control, look) in looks)
        {
            if (control is ExControls.Controls.IExControl exControl)
                exControl.Look = look;
        }

        form.BackColor = theme.PanelBackColor;
        form.ForeColor = theme.PanelForeColor;
        form.Show();
        Pump.Events(10);
        return WindowCapture.Capture(form);
    }

    private static void Button(HostForm form)
    {
        var save = Add(form, new ExButton { Text = "Save", Size = new Size(88, 27) }, 12, 14);
        // predvolene tlacidlo okna (AcceptButton) - ram akcentom
        save.NotifyDefault(true);
        Add(form, new ExButton { Text = "Disabled", Size = new Size(88, 27), Enabled = false }, 108, 14);
        var menu = new ContextMenuStrip();
        menu.Items.Add("PNG image");
        menu.Items.Add("PDF document");
        Add(form, new ExDropDownButton { Text = "Export", Size = new Size(100, 27), DropDownMenu = menu }, 204, 14);
    }

    private static void CheckBox(HostForm form)
    {
        Add(form, new ExCheckBox { Text = "Show line numbers", Checked = true, AutoSize = true }, 12, 12);
        Add(form, new ExCheckBox { Text = "Word wrap", AutoSize = true }, 12, 38);
        Add(form, new ExCheckBox { Text = "Some files", CheckState = CheckState.Indeterminate, AutoSize = true }, 12, 64);
        Add(form, new ExCheckBox { Text = "Read only", Checked = true, Enabled = false, AutoSize = true }, 12, 90);
        Add(form, new ExRadioButton { Text = "Light", Checked = true, AutoSize = true }, 190, 12);
        Add(form, new ExRadioButton { Text = "Dark", AutoSize = true }, 190, 38);
        Add(form, new ExRadioButton { Text = "Follow Windows", Enabled = false, AutoSize = true }, 190, 64);
    }

    private static void CheckedListBox(HostForm form)
    {
        var list = Add(form, new ExCheckedListBox { IntegralHeight = false }, 12, 12, 200, 100);
        list.Items.AddRange(["Bold", "Italic", "Underline", "Strikeout", "Small caps"]);
        list.SetItemChecked(0, true);
        list.SetItemChecked(2, true);
        list.SelectedIndex = 1;
    }

    private static void ComboBox(HostForm form)
    {
        var size = Add(form, new ExComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 12, 14, 110);
        size.Items.AddRange(["Small", "Medium", "Large"]);
        size.SelectedIndex = 1;

        var font = Add(form, new ExComboBox(), 134, 14, 130);
        font.Items.AddRange(["Consolas", "Segoe UI"]);
        font.Text = "Segoe UI";

        var disabled = Add(form, new ExComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Enabled = false }, 276, 14, 110);
        disabled.Items.Add("Disabled");
        disabled.SelectedIndex = 0;
    }

    private static void TextBox(HostForm form)
    {
        Add(form, new ExTextBox { Text = "Hello, world" }, 12, 12, 170);
        Add(form, new ExTextBox { HintText = "Search…" }, 194, 12, 170);
        Add(form, new ExTextBox { Text = "Disabled", Enabled = false }, 12, 44, 170);
        Add(form, new ExTextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Text = string.Join(Environment.NewLine, "First line", "Second line", "Third line", "Fourth line", "Fifth line")
        }, 194, 44, 170, 58);
    }

    private static void MaskedTextBox(HostForm form)
    {
        Add(form, new ExMaskedTextBox { Mask = "00:00", Text = "1230" }, 12, 14, 70);
        Add(form, new ExMaskedTextBox { Mask = "(999) 000-0000", Text = "5551234567" }, 94, 14, 120);
        Add(form, new ExMaskedTextBox { Mask = "00/00/0000", Text = "10142026", Enabled = false }, 226, 14, 90);
    }

    private static void RichTextBox(HostForm form)
    {
        var box = Add(form, new ExRichTextBox(), 12, 12, 300, 90);
        // text az po teme: zmena ForeColor by prepisala farbu zvyraznenych slov
        form.Load += (_, _) =>
        {
            box.Text = "ExRichTextBox keeps everything RichTextBox can do, bold, italic and colored text, "
                + "and draws its border in the colors of the theme.";
            Format(box, "bold", font: FontStyle.Bold);
            Format(box, "italic", font: FontStyle.Italic);
            Format(box, "colored", color: Color.FromArgb(53, 116, 240));
            box.Select(0, 0);
        };
    }

    private static void Format(RichTextBox box, string word, FontStyle? font = null, Color? color = null)
    {
        box.Select(box.Text.IndexOf(word, StringComparison.Ordinal), word.Length);
        if (font is { } style)
            box.SelectionFont = new Font(box.Font, style);
        if (color is { } c)
            box.SelectionColor = c;
    }

    private static void NumericUpDown(HostForm form)
    {
        Add(form, new ExNumericUpDown { Value = 42 }, 12, 14, 80);
        Add(form, new ExNumericUpDown { DecimalPlaces = 2, Increment = 0.25m, Value = 3.5m }, 104, 14, 80);
        Add(form, new ExNumericUpDown { Value = 10, Enabled = false }, 196, 14, 80);
    }

    private static void ListBox(HostForm form)
    {
        string[] days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"];
        var list = Add(form, new ExListBox { IntegralHeight = false }, 12, 12, 180, 100);
        list.Items.AddRange(days);
        list.SelectedIndex = 1;
        var disabled = Add(form, new ExListBox { IntegralHeight = false, Enabled = false }, 204, 12, 180, 100);
        disabled.Items.AddRange(days[..3]);
    }

    private static void Label(HostForm form)
    {
        Add(form, new ExLabel { Text = "ExLabel", AutoSize = true }, 12, 12);
        Add(form, new ExLabel { Text = "Disabled ExLabel", AutoSize = true, Enabled = false }, 12, 36);
        Add(form, new Label { Text = "Label", AutoSize = true }, 160, 12);
        Add(form, new Label { Text = "Disabled Label", AutoSize = true, Enabled = false }, 160, 36);
    }

    private static void GroupBox(HostForm form)
    {
        var editor = Add(form, new ExGroupBox { Text = "Editor" }, 12, 8, 170, 92);
        Add(editor, new ExCheckBox { Text = "Word wrap", Checked = true, AutoSize = true }, 12, 26);
        Add(editor, new ExCheckBox { Text = "Line numbers", AutoSize = true }, 12, 54);

        var disabled = Add(form, new ExGroupBox { Text = "Indentation", Enabled = false }, 194, 8, 170, 92);
        Add(disabled, new ExRadioButton { Text = "Spaces", Checked = true, AutoSize = true }, 12, 26);
        Add(disabled, new ExRadioButton { Text = "Tabs", AutoSize = true }, 12, 54);
    }

    private static void LineSeparator(HostForm form)
    {
        Add(form, new ExLabel { Text = "General", AutoSize = true }, 12, 12);
        Add(form, new ExLineSeparator(), 84, 13, 224, 13);
        Add(form, new ExLabel { Text = "Advanced", AutoSize = true }, 12, 42);
        Add(form, new ExLineSeparator { LineStyle = DashStyle.Dash }, 84, 43, 224, 13);
    }

    private static void TabControl(HostForm form)
    {
        var tabs = Add(form, new ExTabControl(), 12, 12, 330, 120);
        foreach (var name in new[] { "General", "Colors", "Advanced" })
            tabs.TabPages.Add(new TabPage(name) { UseVisualStyleBackColor = true });
        Add(tabs.TabPages[0], new ExCheckBox { Text = "Restore open files", Checked = true, AutoSize = true }, 12, 14);
        Add(tabs.TabPages[0], new ExCheckBox { Text = "Check for updates", AutoSize = true }, 12, 40);
    }

    private static void TableLayoutPanel(HostForm form)
    {
        var table = Add(form, new ExTableLayoutPanel
        {
            ColumnCount = 3,
            RowCount = 3,
            CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        }, 12, 12, 300, 84);
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        string[][] rows = [["Name", "Type", "Size"], ["readme.md", "Markdown", "2 KB"], ["logo.svg", "Image", "1 KB"]];
        for (var row = 0; row < rows.Length; row++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3f));
            for (var column = 0; column < rows[row].Length; column++)
                table.Controls.Add(new ExLabel { Text = rows[row][column], AutoSize = true, Anchor = AnchorStyles.Left }, column, row);
        }
    }

    private static void TreeView(HostForm form)
    {
        var tree = Add(form, new ExTreeView { HideSelection = false, Style = ExTreeViewStyle.Light }, 12, 12, 220, 150);
        var root = new TreeNode("Solution 'Demo'");
        var library = root.Nodes.Add("ExControls");
        library.Nodes.Add("Controls");
        var theming = library.Nodes.Add("Theming");
        library.Nodes.Add("Tools");
        root.Nodes.Add("ExControls.Tests");
        root.Nodes.Add("ExControlsTester");
        tree.Nodes.Add(root);
        tree.ExpandAll();
        tree.SelectedNode = theming;
    }

    private static void PropertyGrid(HostForm form) =>
        Add(form, new ExPropertyGrid { SelectedObject = new SampleSettings() }, 12, 12, 300, 280);

    private static void Calendar(HostForm form)
    {
        var calendar = Add(form, new ExCalendar { TodayDate = Today.Date, SelectionDate = Today.Date }, 12, 12);
        form.ClientSize = new Size(calendar.Right + 12, calendar.Bottom + 12);
    }

    private static void DateTimePicker(HostForm form)
    {
        Add(form, new ExDateTimePicker { Value = Today, Format = DateTimePickerFormat.Long }, 12, 12, 240);
        Add(form, new ExDateTimePicker { Value = Today, Format = DateTimePickerFormat.Short }, 12, 44, 114);
        Add(form, new ExDateTimePicker { Value = Today, Format = DateTimePickerFormat.Time, ShowUpDown = true }, 138, 44, 114);
        Add(form, new ExDateTimePicker { Value = Today, Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false }, 12, 76, 240);
    }

    private static void ColorSelector(HostForm form)
    {
        Add(form, new ExColorSelector { SelectedColor = Color.FromArgb(53, 116, 240), Size = new Size(60, 24) }, 12, 14);
        Add(form, new ExColorSelector { SelectedColor = Color.FromArgb(232, 72, 85), Size = new Size(60, 24) }, 84, 14);
        Add(form, new ExColorSelector { SelectedColor = Color.FromArgb(64, 160, 92), Size = new Size(60, 24) }, 156, 14);
    }

    private static void DataGridView(HostForm form)
    {
        var grid = Add(form, new DataGridView
        {
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }, 12, 12, 330, 100);
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name" });
        grid.Columns.Add(new DataGridViewExCheckBoxColumn { HeaderText = "Visible" });
        var align = new DataGridViewExComboBoxColumn { HeaderText = "Align" };
        align.Items.AddRange("Left", "Center", "Right");
        grid.Columns.Add(align);
        grid.Rows.Add("Title", true, "Center");
        grid.Rows.Add("Subtitle", false, "Left");
        grid.Rows.Add("Footer", true, "Right");
        form.Shown += (_, _) =>
        {
            grid.CurrentCell = null;
            grid.ClearSelection();
        };
    }

    private static void OptionsView(HostForm form)
    {
        var view = new ExOptionsView { Dock = DockStyle.Fill, TreeWidth = 190 };
        // sipky Explorera ako okno nastaveni programov INISSTools (tmava tema prepne strom na tmave sipky sama)
        view.TreeView.Style = ExTreeViewStyle.Light;
        ((ISupportInitialize)view).BeginInit();
        var environment = Page(view, "Environment", null);
        environment.GenerateLinksToChildren = true;
        var general = Page(view, "General", environment);
        Page(view, "Fonts and Colors", environment);
        Page(view, "Text Editor", null);

        Add(general, new ExCheckBox { Text = "Restore open documents", Checked = true, AutoSize = true }, 16, 16);
        Add(general, new ExCheckBox { Text = "Show the status bar", Checked = true, AutoSize = true }, 16, 44);
        Add(general, new ExLabel { Text = "Recently used files:", AutoSize = true }, 16, 78);
        Add(general, new ExNumericUpDown { Value = 10 }, 150, 75, 60);
        form.Controls.Add(view);
        ((ISupportInitialize)view).EndInit();

        view.SelectedPanel = general;
        view.TreeView.ExpandAll();
    }

    private static ExOptionsPanel Page(ExOptionsView view, string text, ExOptionsPanel? parent)
    {
        var panel = new ExOptionsPanel(view);
        view.Panels.Add(panel);
        panel.Node = new OptionsNode { Text = text };
        panel.NodeText = text;
        panel.ParentNode = parent?.Node;
        return panel;
    }

    private static void DockManager(HostForm form)
    {
        var dock = new ExDockManager { Dock = DockStyle.Fill };
        dock.Document.Controls.Add(new ExTextBox
        {
            Multiline = true,
            WordWrap = false,
            Dock = DockStyle.Fill,
            Text = string.Join(Environment.NewLine, "var dock = new ExDockManager { Dock = DockStyle.Fill };",
                "dock.Document.Controls.Add(editor);", "dock.AddPanel(solution, ExDockSide.Left);",
                "dock.AddPanel(output, ExDockSide.Bottom);")
        });
        form.Controls.Add(dock);

        var solution = new ExDockPanel("solution", "Solution");
        var tree = new ExTreeView { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Style = ExTreeViewStyle.Light };
        var root = tree.Nodes.Add("Demo");
        root.Nodes.Add("MainForm.cs");
        root.Nodes.Add("Program.cs");
        root.Nodes.Add("Settings.cs");
        tree.ExpandAll();
        solution.Controls.Add(tree);
        dock.AddPanel(solution, ExDockSide.Left);

        var properties = new ExDockPanel("properties", "Properties");
        properties.Controls.Add(new ExPropertyGrid { Dock = DockStyle.Fill, HelpVisible = false, ToolbarVisible = false, SelectedObject = new SampleSettings() });
        dock.AddPanel(properties, ExDockSide.Right);

        var output = new ExDockPanel("output", "Output");
        output.Controls.Add(new ExTextBox
        {
            Multiline = true,
            Dock = DockStyle.Fill,
            ReadOnly = true,
            Text = "Build started..." + Environment.NewLine + "Build succeeded."
        });
        dock.AddPanel(output, ExDockSide.Bottom);
        var errors = new ExDockPanel("errors", "Error List");
        errors.Controls.Add(new ExListBox { Dock = DockStyle.Fill });
        dock.AddPanel(errors, output);

        dock.SetZoneSize(ExDockSide.Left, 170);
        dock.SetZoneSize(ExDockSide.Right, 200);
        dock.SetZoneSize(ExDockSide.Bottom, 110);
        dock.ShowPanel(output);
    }

    private static void UndoRedo(HostForm form)
    {
        var history = new UndoRedoManager { ManagerEnabled = true };
        foreach (var name in new[] { "Change font", "Delete paragraph", "Insert table", "Bold", "Type \"Hello\"" })
            history.AddCommand(new DemoCommand(name));

        var undoList = new ToolStripUndoRedoActionChooser();
        undoList.Chooser.CountText = count => count == 1 ? "Undo 1 action" : $"Undo {count} actions";
        var undo = new ToolStripSplitButton("Undo") { DropDown = undoList };
        undo.DropDownOpening += (_, _) => undoList.Chooser.SetCommands(history.GetUndoHistory());
        var strip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        strip.Items.Add(undo);
        strip.Items.Add(new ToolStripSplitButton("Redo") { Enabled = false });

        form.Controls.Add(new ExTextBox
        {
            Multiline = true,
            Dock = DockStyle.Fill,
            Text = "Hello" + Environment.NewLine + Environment.NewLine + "A document with a history of changes."
        });
        form.Controls.Add(strip);
        form.Tag = undo;
    }

    // otvoreny zoznam pod tlacidlom Undo, mysou vybrane tri akcie
    private static void ShowUndoList(HostForm form)
    {
        var undo = (ToolStripSplitButton)form.Tag!;
        undo.ShowDropDown();
        Pump.Events(10);
        var list = undo.DropDown.Controls.Cast<Control>()
            .SelectMany(Descendants).OfType<ListBox>().First();
        var item = list.GetItemRectangle(2);
        WindowCapture.MouseMove(list, new Point(item.X + 20, item.Y + item.Height / 2));
        Pump.Events(10);
    }

    private static IEnumerable<Control> Descendants(Control control) =>
        new[] { control }.Concat(control.Controls.Cast<Control>().SelectMany(Descendants));

    private static Bitmap MessageBox(DocStyle style)
    {
        var theme = style.Theme;
        ExMessageBox.Style = theme.Look == ExLook.System ? new ExMessageBoxStyle() : new ExMessageBoxStyle
        {
            Look = theme.Look,
            UseDarkTitleBar = style.IsDark,
            BackColor = theme.BoxBackColor,
            ForeColor = theme.BoxForeColor,
            FooterBackColor = theme.PanelBackColor,
            ButtonBackColor = theme.ButtonBackColor,
            ButtonForeColor = theme.ButtonForeColor,
            ButtonBorderColor = theme.BorderColor,
            AccentColor = theme.AccentColor
        };

        // okno spravy je modalne - snimku urobi casovac, kym ShowDialog caka
        Bitmap? shot = null;
        using var timer = new System.Windows.Forms.Timer { Interval = 300 };
        timer.Tick += (_, _) =>
        {
            var box = Application.OpenForms.OfType<ExMessageBoxForm>().FirstOrDefault();
            if (box is null)
                return;

            timer.Stop();
            Pump.Events();
            shot = WindowCapture.Capture(box);
            box.Close();
        };
        timer.Start();

        // texty tlacidiel su spolocne pre vsetky spravy, predvolene v jazyku Windows
        ExMessageBox.ButtonYesText = "Save";
        ExMessageBox.ButtonNoText = "Don't save";
        ExMessageBox.ButtonCancelText = "Cancel";
        var message = new ExMessageBox("Do you want to save the changes to Untitled.txt?", "ExControls")
        {
            Buttons = MessageBoxButtons.YesNoCancel,
            Icon = MessageBoxIcon.Question
        };
        message.Show();
        return shot ?? throw new InvalidOperationException("The message box was not captured.");
    }

    private static Bitmap FormWithTitleBar(DocStyle style)
    {
        using var form = new DemoForm { Text = "ExControls", ClientSize = new Size(460, 226) };
        // hlavna ponuka v zahlavi: vlavo, text formulara vo volnom mieste za nou (ako ExControlsTester)
        var menu = new MenuStrip { Dock = DockStyle.Left, LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow };
        foreach (var name in new[] { "File", "Edit", "View", "Help" })
            menu.Items.Add(new ToolStripMenuItem(name));
        var titleBar = new ExTitleBar();
        titleBar.Controls.Add(menu);
        form.Controls.Add(titleBar);
        form.MainMenuStrip = menu;

        var content = new Panel { Dock = DockStyle.Fill };
        form.Controls.Add(content);
        content.BringToFront();
        Add(content, new ExLabel { Text = "Name:", AutoSize = true }, 16, 20);
        Add(content, new ExTextBox { Text = "Demo project" }, 110, 16, 330);
        Add(content, new ExLabel { Text = "Template:", AutoSize = true }, 16, 54);
        var template = Add(content, new ExComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, 110, 50, 330);
        template.Items.AddRange(["Windows Forms App", "Class Library"]);
        template.SelectedIndex = 0;
        Add(content, new ExCheckBox { Text = "Use the dark theme", Checked = style.IsDark, AutoSize = true }, 110, 86);
        Add(content, new ExCheckBox { Text = "Create a Git repository", Checked = true, AutoSize = true }, 110, 112);
        Add(content, new ExButton { Text = "Create", Size = new Size(88, 27) }, 256, 152);
        Add(content, new ExButton { Text = "Cancel", Size = new Size(88, 27) }, 352, 152);

        ApplyStyle(form, style);
        if (style.Theme.Look != ExLook.System)
        {
            form.TitleBarBackColor = style.Theme.PanelBackColor;
            form.TitleBarForeColor = style.Theme.PanelForeColor;
        }

        form.Show();
        WindowCapture.ShowAsActive(form);
        Pump.Events(10);
        return WindowCapture.Capture(form);
    }
}

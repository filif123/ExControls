using System.Globalization;
using ExControls.Providers;

namespace ExControls.Test;

/// <summary>
/// Test of <see cref="UndoRedoManager" /> with <see cref="ToolStripUndoRedoActionChooser" />: adding and removing items of a
/// list are undoable commands, the split buttons Späť and Znovu undo or redo one action, their drop-downs several actions at
/// once; Uložiť marks the saved state (the title shows an asterisk while the list differs from it).
/// </summary>
public sealed class UndoRedoForm : Form
{
    private readonly UndoRedoManager _history = new() { ManagerEnabled = true };
    private readonly ExListBox _items = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly MenuStrip _menu = new();
    private readonly ToolStripMenuItem _miDarkTheme = new("&Tmavá téma") { CheckOnClick = true, Checked = true };
    private readonly ToolStripSplitButton _undo = new("Späť");
    private readonly ToolStripSplitButton _redo = new("Znovu");
    private readonly ToolStripUndoRedoActionChooser _undoList = new();
    private readonly ToolStripUndoRedoActionChooser _redoList = new();
    private int _counter;

    public UndoRedoForm()
    {
        TesterTheme.Register();
        Text = "ExControls – späť a znovu";
        ClientSize = new Size(520, 360);
        StartPosition = FormStartPosition.CenterScreen;

        var miWindow = new ToolStripMenuItem("&Okno");
        miWindow.DropDownItems.Add(_miDarkTheme);
        _miDarkTheme.Click += (_, _) => ApplyTesterTheme();

        SetUpButton(_undo, _undoList, () => _history.GetUndoHistory(), () => _history.Undo(), command => _history.Undo(command),
            count => "Späť " + Actions(count));
        SetUpButton(_redo, _redoList, () => _history.GetRedoHistory(), () => _history.Redo(), command => _history.Redo(command),
            count => "Znovu " + Actions(count));
        _menu.Items.AddRange([miWindow, _undo, _redo]);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 130, FlowDirection = FlowDirection.TopDown, Padding = new Padding(8) };
        buttons.Controls.Add(Button("&Pridať", (_, _) => AddItem()));
        buttons.Controls.Add(Button("&Odstrániť", (_, _) => RemoveItem()));
        buttons.Controls.Add(Button("&Uložiť", (_, _) =>
        {
            _history.SetSavedState();
            UpdateState();
        }));

        Controls.Add(_items);
        Controls.Add(buttons);
        Controls.Add(_menu);
        MainMenuStrip = _menu;

        _history.CommandAdded += (_, _) => UpdateState();
        _history.UndoRedoStateChanged += (_, _) => UpdateState();
        UpdateState();
        ApplyTesterTheme();
    }

    // slovensky plural: 1 akciu, 2-4 akcie, 5 akcii
    private static string Actions(int count) => count.ToString(CultureInfo.CurrentCulture) + count switch
    {
        1 => " akciu",
        >= 2 and <= 4 => " akcie",
        _ => " akcií"
    };

    private static void SetUpButton(ToolStripSplitButton button, ToolStripUndoRedoActionChooser list,
        Func<IEnumerable<IUndoRedoCommand>> history, Action step, Action<IUndoRedoCommand> moveTo, Func<int, string> countText)
    {
        button.DropDown = list;
        list.Chooser.CountText = countText;
        button.ButtonClick += (_, _) => step();
        button.DropDownOpening += (_, _) => list.Chooser.SetCommands(history());
        list.Chooser.CommandChosen += (_, _) => moveTo(list.Chooser.FinalCommand!);
    }

    private static ExButton Button(string text, EventHandler click)
    {
        var button = new ExButton { Text = text, Size = new Size(110, 27) };
        button.Click += click;
        return button;
    }

    private void AddItem()
    {
        var item = "Položka " + (++_counter).ToString(CultureInfo.CurrentCulture);
        _items.Items.Add(item);
        // prikaz sa zapise az po vykonani zmeny - manazer ju sam nevykona
        _history.AddCommand(new AddCommand(_items.Items, item));
    }

    private void RemoveItem()
    {
        var index = _items.SelectedIndex;
        if (index < 0)
            return;

        var item = (string)_items.Items[index];
        _items.Items.RemoveAt(index);
        _history.AddCommand(new RemoveCommand(_items.Items, index, item));
    }

    private void UpdateState()
    {
        _undo.Enabled = _history.CanUndo;
        _redo.Enabled = _history.CanRedo;
        _undo.ToolTipText = _history.CanUndo ? "Späť: " + _history.GetUndoText() : "";
        _redo.ToolTipText = _history.CanRedo ? "Znovu: " + _history.GetRedoText() : "";
        Text = "ExControls – späť a znovu" + (_history.IsInSavedState() ? "" : " *");
    }

    private void ApplyTesterTheme()
    {
        var theme = _miDarkTheme.Checked ? TesterTheme.Dark : TesterTheme.Light;
        BackColor = theme.PanelBackColor;
        ForeColor = theme.PanelForeColor;
        ExThemer.Apply(Controls, theme);
        // rozbalovacie zoznamy nie su prvky formulara, tema ich nenajde sama
        _undoList.ApplyTheme(theme);
        _redoList.ApplyTheme(theme);
        // ExListBox nema vlastnu temu (v programoch ho styluje obsluha ListBox)
        _items.Look = ExLook.Windows10;
        _items.BackColor = theme.BoxBackColor;
        _items.ForeColor = theme.BoxForeColor;
        _items.SelectedRowBackColor = theme.HighlightBackColor;
        _items.SelectedRowForeColor = theme.HighlightForeColor;
        _items.BorderColor = theme.BorderColor;
    }

    private sealed class AddCommand(ListBox.ObjectCollection items, string item) : IUndoRedoCommand
    {
        public string CommandName => $"Pridať {item}";
        public void Undo() => items.Remove(item);
        public void Redo() => items.Add(item);
    }

    private sealed class RemoveCommand(ListBox.ObjectCollection items, int index, string item) : IUndoRedoCommand
    {
        public string CommandName => $"Odstrániť {item}";
        public void Undo() => items.Insert(index, item);
        public void Redo() => items.RemoveAt(index);
    }
}

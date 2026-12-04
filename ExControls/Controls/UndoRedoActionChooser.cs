using System.Globalization;
using ExControls.Providers;

namespace ExControls;

/// <summary>
/// List of Undo/Redo actions like the drop-down of the Undo button in Visual Studio or Office: moving the mouse selects the
/// actions up to the one under the cursor, a click chooses them (<see cref="FinalCommand" />, <see cref="CommandChosen" />).
/// The line under the list shows the number of selected actions (<see cref="CountText" />).
/// </summary>
/// <remarks>
/// Fill the list with <see cref="SetCommands" /> before it is shown, the newest action first (as
/// <see cref="UndoRedoManager.GetUndoHistory" /> returns them), and pass <see cref="FinalCommand" /> to
/// <see cref="UndoRedoManager.Undo(IUndoRedoCommand)" />, which undoes all actions up to and including it.
/// <see cref="ToolStripUndoRedoActionChooser" /> shows the list as a drop-down of a tool strip button.
/// </remarks>
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.UndoRedoActionChooser.ico")]
public partial class UndoRedoActionChooser : UserControl, IThemeable
{
    private readonly List<IUndoRedoCommand> _commands = [];
    private Func<int, string> _countText = DefaultCountText;

    /// <summary>Initializes a new instance of the <see cref="UndoRedoActionChooser" /> class.</summary>
    public UndoRedoActionChooser()
    {
        InitializeComponent();
        UpdateCount(0);
    }

    /// <summary>
    /// The last chosen action - the actions from the first one up to it are to be undone or redone; <see langword="null" />
    /// until the user chooses an action.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IUndoRedoCommand? FinalCommand { get; private set; }

    /// <summary>
    /// Gets or sets the text under the list for the number of selected actions, for example
    /// <c>count => $"Undo {count} actions"</c>. The library has no UI texts of its own language, the default is
    /// "1 action" or "{count} actions".
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<int, string> CountText
    {
        get => _countText;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _countText = value;
            UpdateCount(lbActions.SelectedIndices.Count);
        }
    }

    /// <summary>
    /// Occurs when the user chooses an action with a click; <see cref="FinalCommand" /> is the chosen action.
    /// </summary>
    public event EventHandler? CommandChosen;

    /// <summary>
    /// Replaces the actions in the list, the newest first, and selects the first one.
    /// </summary>
    /// <param name="commands">actions to show, for example <see cref="UndoRedoManager.GetUndoHistory" /></param>
    public void SetCommands(IEnumerable<IUndoRedoCommand> commands)
    {
        ArgumentNullException.ThrowIfNull(commands);

        _commands.Clear();
        _commands.AddRange(commands);
        lbActions.BeginUpdate();
        lbActions.Items.Clear();
        foreach (var command in _commands)
            lbActions.Items.Add(command.CommandName);
        lbActions.EndUpdate();
        OnShown();
    }

    /// <summary>
    /// Clears the chosen action and selects the first one; call it whenever the list is shown
    /// (<see cref="ToolStripUndoRedoActionChooser" /> does it when it opens).
    /// </summary>
    public void OnShown()
    {
        FinalCommand = null;
        SelectUpTo(_commands.Count == 0 ? -1 : 0);
    }

    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        ExThemer.KeepDefaults(lbActions, theme, nameof(BackColor), nameof(ForeColor));
        ExThemer.KeepDefaults(this, theme, nameof(BackColor), nameof(ForeColor));
        ExThemer.KeepDefaults(lActionsCount, theme, nameof(ForeColor));
        if (theme.Look == ExLook.System)
            return;

        lbActions.BackColor = theme.BoxBackColor;
        lbActions.ForeColor = theme.BoxForeColor;
        BackColor = theme.PanelBackColor;
        ForeColor = theme.PanelForeColor;
        lActionsCount.ForeColor = theme.LabelForeColor;
    }

    /// <summary>Raises the <see cref="CommandChosen" /> event.</summary>
    /// <param name="e">data of the event</param>
    protected virtual void OnCommandChosen(EventArgs e) => CommandChosen?.Invoke(this, e);

    /// <summary>
    /// Selects the actions from the first one up to the given index (-1 = none).
    /// </summary>
    internal void SelectUpTo(int index)
    {
        lbActions.BeginUpdate();
        lbActions.SelectedIndices.Clear();
        for (var i = 0; i <= index && i < _commands.Count; i++)
            lbActions.SelectedIndices.Add(i);
        lbActions.EndUpdate();
        UpdateCount(lbActions.SelectedIndices.Count);
    }

    /// <summary>
    /// Chooses the actions up to the given index, as a click on it does.
    /// </summary>
    internal void Choose(int index)
    {
        if (index < 0 || index >= _commands.Count)
            return;

        SelectUpTo(index);
        FinalCommand = _commands[index];
        OnCommandChosen(EventArgs.Empty);
    }

    /// <summary>
    /// Text under the list (for tests).
    /// </summary>
    internal string CountLabelText => lActionsCount.Text;

    private void UpdateCount(int count) => lActionsCount.Text = _countText(count);

    private static string DefaultCountText(int count) =>
        count == 1 ? "1 action" : count.ToString(CultureInfo.CurrentCulture) + " actions";

    private void LbActions_MouseMove(object? sender, MouseEventArgs e)
    {
        var index = lbActions.IndexFromPoint(e.Location);
        if (index != ListBox.NoMatches && index != lbActions.SelectedIndices.Count - 1)
            SelectUpTo(index);
    }

    // zvolena akcia podla polohy mysi - klik v MultiSimple by jej vyber prepol a posledna vybrata by bola predchadzajuca
    private void LbActions_MouseClick(object? sender, MouseEventArgs e)
    {
        var index = lbActions.IndexFromPoint(e.Location);
        if (index != ListBox.NoMatches)
            Choose(index);
    }
}

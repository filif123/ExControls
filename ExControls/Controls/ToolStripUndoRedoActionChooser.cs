﻿using System.Windows.Forms.Design;

namespace ExControls;

/// <summary>
/// Drop-down with a list of Undo/Redo actions (<see cref="UndoRedoActionChooser" />), for example the
/// <see cref="ToolStripDropDownItem.DropDown" /> of a <see cref="ToolStripSplitButton" />. It selects the newest action when
/// it opens and closes when the user chooses an action.
/// </summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.ContextMenuStrip)]
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ToolStripUndoRedoActionChooser.ico")]
public class ToolStripUndoRedoActionChooser : ToolStripDropDown, IThemeable
{
    /// <summary>
    /// The list of actions in the drop-down.
    /// </summary>
    public UndoRedoActionChooser Chooser { get; }

    /// <summary>Initializes a new instance of the <see cref="ToolStripUndoRedoActionChooser" /> class.</summary>
    public ToolStripUndoRedoActionChooser()
    {
        Chooser = new UndoRedoActionChooser();
        Chooser.CommandChosen += (_, _) => Close(ToolStripDropDownCloseReason.ItemClicked);
        // preferovana velkost UserControl s ukotvenym obsahom je takmer nulova - ponuka by mala 2 px; hostitel ma velkost zoznamu
        base.Items.Add(new ToolStripControlHost(Chooser)
        {
            AutoSize = false,
            Size = Chooser.Size,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        });
    }

    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        ExThemer.KeepDefaults(this, theme, nameof(BackColor));
        Chooser.ApplyTheme(theme);
        if (theme.Look != ExLook.System)
            BackColor = theme.PanelBackColor;
    }

    /// <inheritdoc />
    protected override void OnOpening(CancelEventArgs e)
    {
        Chooser.OnShown();
        base.OnOpening(e);
    }
}

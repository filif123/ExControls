# Controls

Each control below either extends a WinForms control, so it keeps its whole API, or adds a control that WinForms
lacks. Extended controls draw like the WinForms control until a [theme](../articles/themes.md) switches them to the
Windows 10 or Windows 11 look, which draws the shapes of that Windows version in the colors of the theme. Every page
shows the control in the system look and in a light and a dark theme.

## Extended controls

| Control | Extends | What it adds |
| --- | --- | --- |
| [ExButton](button.md) | `Button` | Windows 10 and Windows 11 button in any colors, states in the accent color. |
| [ExDropDownButton](button.md#drop-down-menu) | `ExButton` | A button with a drop-down menu. |
| [ExCheckBox](check-box.md) | `CheckBox` | Box, check mark and text drawn like Windows in any colors, also when disabled. |
| [ExRadioButton](check-box.md) | `RadioButton` | Circle, mark and text drawn like Windows in any colors, also when disabled. |
| [ExCheckedListBox](checked-list-box.md) | `CheckedListBox` | Check boxes like `ExCheckBox`, items in its own colors. |
| [ExComboBox](combo-box.md) | `ComboBox` | Field, button and drop-down list like Windows in any colors. |
| [ExForm](form.md) | `Form` | Caption and border colors, dark caption, corners and backdrop of Windows 11, custom title bar. |
| [ExGroupBox](group-box.md) | `GroupBox` | Border with its own color, thickness and style, text color when disabled. |
| [ExLabel](label.md) | `Label` | Text color of a disabled label. |
| [ExListBox](list-box.md) | `ListBox` | Border, selected row and disabled colors of its own. |
| [ExMaskedTextBox](masked-text-box.md) | `MaskedTextBox` | Border like a Windows text box in any colors. |
| [ExNumericUpDown](numeric-up-down.md) | `NumericUpDown` | Single border with the up-down buttons inside, in any colors. |
| [ExPropertyGrid](property-grid.md) | `PropertyGrid` | Shown and hidden properties, search, access to the buttons of its toolbar. |
| [ExRichTextBox](rich-text-box.md) | `RichTextBox` | Border in its own color, highlighted on focus and hover. |
| [ExTabControl](tab-control.md) | `TabControl` | Tab headers and border in its own colors, cancelable tab change. |
| [ExTableLayoutPanel](table-layout-panel.md) | `TableLayoutPanel` | Cell borders with their own color and thickness. |
| [ExTextBox](text-box.md) | `TextBox` | Border like a Windows text box in any colors, `HintText` that also works in a composited window. |
| [ExTreeView](tree-view.md) | `TreeView` | Hidden nodes that stay in the tree, the Explorer theme. |
| [ExToolStripComboBox](combo-box.md#in-a-tool-strip) | `ToolStripControlHost` | `ExComboBox` as a tool strip item. |

## Added controls

| Control | What it does |
| --- | --- |
| [ExCalendar](calendar.md) | Month calendar drawn completely by the library, with its own colors. |
| [ExDateTimePicker](date-time-picker.md) | Date and time picker drawn by the library with the API of `DateTimePicker`. |
| [ExColorSelector](color-selector.md) | Shows a color, a click opens a color dialog. |
| [ExDockManager](../articles/dock-manager.md) | Dockable tool panels like Visual Studio or Rider. |
| [ExLineSeparator](line-separator.md) | Horizontal or vertical line with its own thickness, color and dash style. |
| [ExOptionsView](options-view.md) | Settings window with a searchable tree of pages like Visual Studio. |
| [ExTitleBar](../articles/title-bar.md) | Custom title bar of `ExForm` with the main menu. |
| [UndoRedoActionChooser](../articles/undo-redo.md#undoing-several-actions) | List of actions to undo or redo at once, also as a tool strip drop-down (`ToolStripUndoRedoActionChooser`). |

## Dialogs and components

| Type | What it does |
| --- | --- |
| [ExMessageBox](message-box.md) | Message box in the theme colors with the API of `MessageBox`. |
| [ExFolderBrowserDialog](folder-browser-dialog.md) | The folder dialog of Windows Vista and newer for .NET Framework. |
| [UndoRedoManager](../articles/undo-redo.md) | History of undo and redo commands. |
| [BackwardForwardProvider](../articles/undo-redo.md#back-and-forward) | History of back and forward navigation. |

## DataGridView columns

| Column | What it does |
| --- | --- |
| [DataGridViewExCheckBoxColumn](data-grid-view-columns.md) | Check box cells drawn like `ExCheckBox`. |
| [DataGridViewExComboBoxColumn](data-grid-view-columns.md) | Combo box cells drawn like `ExComboBox`. |

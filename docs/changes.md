# Changes

What changed in each version of ExControls 3 and how to migrate. The package versions are on
[nuget.org](https://www.nuget.org/packages/ExControls), the documentation of ExControls 2 (versions 2.0 to 2.2) is in
the version picker at the top of the page.

## 3.0

ExControls 3 separates the look of the controls from their colors. A theme sets the colors, the new `Look` property sets
how the controls are drawn: by Windows (`ExLook.System`) or by the controls themselves like a Windows 10 or Windows 11
control in the colors of the theme. The flat custom style of ExControls 2 is gone, see [Themes](articles/themes.md).

### Looks

- `ExLook` has three values: `System` (Windows draws the control, the custom colors are not used), `Windows10` and
  `Windows11` (the control draws itself like a Win32 control of that Windows version in its own colors). Every Ex*
  control, the `DataGridViewExCheckBoxColumn` and `DataGridViewExComboBoxColumn` columns and their cells,
  `ExMessageBoxStyle` and `ExTheme` have a `Look` property; the controls raise `LookChanged` when it changes.
- `ExTheme.Look` defaults to `ExTools.WindowsLook`, the look of the running Windows version. With the default colors of
  `ExTheme` (system colors) the Windows 10 and Windows 11 looks match the system look of that Windows version. In a dark
  palette they keep the shapes of Windows: rounded buttons with a darker bottom edge, the default button with an accent
  border, check boxes and radio buttons filled with the accent color (Windows 11) and text boxes with a bottom line.
- `ExTheme.AccentColor` (#0067C0, the accent of Win32 controls in Windows 11) and `AccentForeColor` color the default
  button, the hover and pressed states, checked check boxes and radio buttons and the focus border or line of text
  boxes. The controls that use it have an `AccentColor` property (`ExButton`, `ExCheckBox`, `ExRadioButton`,
  `ExCheckedListBox`, `ExComboBox`, `ExTextBox`, `ExMaskedTextBox`, `ExNumericUpDown`, `ExDateTimePicker`,
  `DataGridViewExCheckBoxColumn`), check boxes and radio buttons also `AccentForeColor`. A dark theme usually sets a light
  accent with a dark mark, as Windows does (#60CDFF with black).
- A button color that is a system color (`SystemColors.Control` or `SystemColors.ButtonFace`) draws the button face of
  the Windows version (#E1E1E1 in Windows 10, #FDFDFD in Windows 11). `ExButton.BackColor` keeps returning the system
  color.
- `ExComboBox` with `DropDownList` is drawn as a button with an arrow, an editable one as a text box with a frame. The
  height of the field is the same as in Windows also in the Windows 10 and Windows 11 looks (it was 1 px higher with
  Segoe UI 9); `ItemHeight` sets only the items of the list. The text of a disabled combo box fades to the background of
  the field.
- `ExComboBox.DropDownSelectedRowForeColor` sets the text color of the selected row of the drop-down list (the theme sets
  `HighlightForeColor`). The drop-down list of `ExComboBox`, `ExToolStripComboBox` and the combo box column takes the box
  color of the theme, so it is white in a light theme like in Windows.
- Text boxes in the Windows 11 look have nearly invisible sides and a darker bottom line like Windows; the strokes are
  shades of the text color over the background, `BorderColor` is used only for a field without its own colors. In the
  Windows 10 look the border keeps at least a 2:1 contrast with the background.
- `ExNumericUpDown` has a single border around the field and the spin buttons, the buttons are inside it and have the
  same height. In the Windows 11 look `ExNumericUpDown`, `ExDateTimePicker` and the editable `ExComboBox` have rounded
  corners.
- `ExDropDownButton` draws its arrow as the chevron of the look.
- The caption of `ExGroupBox` is where Windows draws it instead of after `Padding.Left`: the text starts 6 px from the
  left and the frame line is interrupted from 8 px to the end of the text.
- The selected tab of `ExTabControl` uses `ActiveHeaderForeColor`.
- `ExMessageBoxStyle` has `AccentColor` and `ButtonFocusBorderColor` for the buttons of the message box.
- `DataGridViewExComboBoxCell` draws its text without the background of the cell style, so the cell has one color under
  the text too.

### High contrast

While a Windows contrast theme is on (Settings → Accessibility → Contrast themes), the controls follow it instead of the
application theme ([#3](https://github.com/filif123/ExControls/issues/3)):

- `ExThemer.Apply` applies `ExTheme.CreateHighContrast()` instead of the given theme: the system look, the system colors
  of the contrast theme, borders in `SystemColors.WindowFrame`, the accent in `SystemColors.Highlight` and no dark scroll
  bars. Self-drawn controls (`ExCalendar`, `ExDateTimePicker`, `ExLineSeparator`, `ExTitleBar` with the caption colors)
  take the system colors too. `ExTheme.IsHighContrast` marks such a theme.
- When the contrast theme is turned on or off, `ExThemer` applies the themes of the controls again and raises
  `ExThemer.HighContrastChanged`, so an application can restyle what it themes by itself. `ExThemer.IsHighContrast` tells
  whether a contrast theme is on.
- `ExThemer.FollowHighContrast = false` keeps the application themes in high contrast.

Handlers registered through `ExThemer.Register<T>` get the contrast theme like the Ex* controls, so a handler that
returns to the system colors for `ExLook.System` needs no change.

### Breaking changes

- `DefaultStyle` and `DefaultStyleChanged` of the controls, columns and cells are obsolete and will be removed in
  ExControls 4. `DefaultStyle = true` sets `Look = ExLook.System`, `false` keeps a custom look or sets
  `ExTools.WindowsLook`. `ExTheme.UseSystemStyle` is obsolete in the same way, `ExMessageBoxStyle.DefaultStyle` (`bool?`)
  was replaced by `Look` (`ExLook?`).
- `IExControl` has `Look` and `LookChanged` instead of `DefaultStyle` and `DefaultStyleChanged`, the protected
  `OnDefaultStyleChanged` methods were replaced by `OnLookChanged`.
- Controls that used the flat custom style (`DefaultStyle = false` or a theme with `UseSystemStyle = false`) now draw the
  Windows 10 or Windows 11 look.
- The colors of `ExFlatButtonAppearance` only override the hover, pressed and focus states of the Windows looks; an empty
  color keeps the state derived from the accent color. The theme no longer sets them, `BorderSize` applies only to the
  Windows 10 look (the Windows 11 look always has a 1 px rounded border).
- `ExComboBox.StyleHighlight` and `StyleSelected`, `ExNumericUpDown.HighlightColor` and `SelectedButtonColor` and
  `ExDateTimePicker.HighlightColor` have no effect: the states of the Windows looks come from the accent color, as in
  Windows.

### Migration from 2.x

- Replace `DefaultStyle = true` with `Look = ExLook.System`. Remove `DefaultStyle = false` from the designer files, the
  control then takes the look of the theme. The obsolete properties compile with warning CS0618, which stops a build
  with `TreatWarningsAsErrors`.
- In themes replace `UseSystemStyle = true` with `Look = ExLook.System`, in handlers `theme.UseSystemStyle` with
  `theme.Look == ExLook.System`.
- Subclasses that override `OnDefaultStyleChanged` override `OnLookChanged`, implementations of `IExControl` implement
  `Look` and `LookChanged`.
- Set `AccentColor` and `AccentForeColor` in a dark theme; the default accent is meant for a light background.
- Review forms that used the custom style: buttons, check boxes and text boxes keep their sizes but have the shapes of
  the Windows look.

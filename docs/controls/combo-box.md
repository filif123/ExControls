# ExComboBox

`ExComboBox` is a `ComboBox` that draws itself like a Windows 10 or Windows 11 combo box in any colors, including its
drop-down list.
`ExToolStripComboBox` hosts it in a tool strip and `DataGridViewExComboBoxColumn` in a grid.

# [System](#tab/system)

![ExComboBox in the system look](../images/controls/combo-box-system.png)

# [Light](#tab/light)

![ExComboBox in a light theme](../images/controls/combo-box-light.png)

# [Dark](#tab/dark)

![ExComboBox in a dark theme](../images/controls/combo-box-dark.png)

---

## Windows looks

In the Windows 10 and Windows 11 looks a combo box to pick from (`DropDownList`) is a button with an arrow in the button
color, an editable one is a text box with a frame, rounded in Windows 11. The hover, pressed and focus states come from
`AccentColor`. The field has the same height as a combo box drawn by Windows with the same font; `ItemHeight` sets only
the items of the list.

The colors come from four `ExComboBoxStyle` objects, `StyleNormal` and `StyleDisabled` matter in the looks:

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the combo box like that Windows version. |
| `AccentColor` | Hover and pressed states of a combo box to pick from, border of an editable one with focus. |
| `StyleNormal` | Field (`BackColor`, `ForeColor`), its `BorderColor` and `ArrowColor`, `ButtonBackColor` of a combo box to pick from. |
| `StyleDisabled` | Background and text of a disabled combo box. |
| `DropDownBackColor` | Background of the drop-down list. |
| `DropDownSelectedRowBackColor`, `DropDownSelectedRowForeColor` | Selected row of the drop-down list. |
| `UseDarkScrollBar` | Dark scroll bars of the drop-down list. |

Each style has `BackColor`, `ForeColor`, `BorderColor`, `ArrowColor`, `ButtonBackColor`, `ButtonBorderColor` and
`ButtonRenderFirst`; `StyleHighlight` and `StyleSelected` are not used by the looks, the hover and focus states come
from the accent color. `BackColor` and `ForeColor` of the control are written into `StyleNormal` as well.

## Theme

| Theme color | Used for |
| --- | --- |
| `BoxBackColor`, `BoxForeColor` | Field, arrow and drop-down list, text of a disabled combo box faded towards the field. |
| `ButtonBackColor` | Combo box to pick from. |
| `BorderColor` | Border. |
| `AccentColor` | Hover and pressed states, border with focus. |
| `HighlightBackColor`, `HighlightForeColor` | Selected row of the drop-down list. |
| `DarkScrollBars` | Scroll bars of the drop-down list. |

A combo box set to a Windows look in the designer keeps it and takes the colors of the theme also when a theme with the
system look is applied.

## In a tool strip

`ExToolStripComboBox` is a `ToolStripControlHost` with the API of `ToolStripComboBox` (`Items`, `SelectedIndex`,
`DropDownStyle`, `SelectedIndexChanged`…) and the hosted control in `ComboBox`. Its theme uses `ButtonBackColor` and
`ButtonForeColor` for the field, so it matches the buttons of the tool strip. A handler for the tool strip applies the
theme to it:

```csharp
foreach (var item in toolStrip.Items.OfType<IThemeable>())
    item.ApplyTheme(theme);
```

## API

- <xref:ExControls.ExComboBox>, <xref:ExControls.ExComboBoxStyle>
- <xref:ExControls.ExToolStripComboBox>
- [DataGridView columns](data-grid-view-columns.md)

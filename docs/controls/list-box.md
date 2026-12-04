# ExListBox

`ExListBox` is a `ListBox` that draws its border with its own color and thickness, the selected rows in their own
colors and a disabled list in its own colors.

# [System](#tab/system)

![ExListBox in the system look](../images/controls/list-box-system.png)

# [Light](#tab/light)

![ExListBox in a light theme](../images/controls/list-box-light.png)

# [Dark](#tab/dark)

![ExListBox in a dark theme](../images/controls/list-box-dark.png)

---

## Windows looks

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the list like that Windows version. |
| `BorderColor`, `BorderThickness` | Border of the list. |
| `SelectedRowBackColor`, `SelectedRowForeColor` | Background and text of the selected rows. |
| `DisabledBorderColor`, `DisabledBackColor`, `DisabledForeColor` | Colors of a disabled list, which doesn't show its selection. |

## Theme

| Theme color | Used for |
| --- | --- |
| `BoxBackColor`, `BoxForeColor` | Background and text, also in the system look. |
| `HighlightBackColor`, `HighlightForeColor` | Selected rows. |
| `BorderColor` | Border, also of a disabled list. |
| `PanelBackColor` | Background of a disabled list, its text is `BoxForeColor` faded towards it. |
| `DarkScrollBars` | Scroll bars. |

In the Windows looks a list with a border gets a 1 px border (`BorderStyle.FixedSingle`), a list without a border stays
without one. A list designed with a Windows look keeps it also when a theme with the system look is applied.

## API

- <xref:ExControls.ExListBox>

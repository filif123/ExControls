# ExCheckedListBox

`ExCheckedListBox` is a `CheckedListBox` that draws its items with its own box, check mark, highlight and focus colors.

# [System](#tab/system)

![ExCheckedListBox in the system style](../images/controls/checked-list-box-system.png)

# [Light](#tab/light)

![ExCheckedListBox in a light theme](../images/controls/checked-list-box-light.png)

# [Dark](#tab/dark)

![ExCheckedListBox in a dark theme](../images/controls/checked-list-box-dark.png)

---

## Custom style

With `DefaultStyle = false` the list draws the items itself. It repaints only the items under the mouse and raises
`MouseMove` and `MouseLeave` like in the system style.

| Property | Description |
| --- | --- |
| `BorderColor` | Border of the check boxes. |
| `SquareBackColor` | Background of the check boxes. |
| `MarkColor` | Check mark. |
| `HighlightColor` | Border and mark under the mouse. |
| `FocusedBackColor` | Background of the focused row. |
| `DisabledForeColor` | Text of a disabled list. |

## Theme

`BoxBackColor` and `BoxForeColor` color the list and its check boxes, `BorderColor` the boxes and the focused row,
`MarkColor` the check marks and `HighlightBackColor` the box under the mouse. A list with a border gets
`BorderStyle.FixedSingle` and a 1 px border in `BorderColor` (`ExTools.SetBorderColor`), a list without a border stays
without one. `DarkScrollBars` switches the scroll bar.

## API

- <xref:ExControls.ExCheckedListBox>

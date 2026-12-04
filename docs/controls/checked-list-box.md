# ExCheckedListBox

`ExCheckedListBox` is a `CheckedListBox` that draws its check boxes like Windows 10 or Windows 11 and its items in its own
colors.

# [System](#tab/system)

![ExCheckedListBox in the system look](../images/controls/checked-list-box-system.png)

# [Light](#tab/light)

![ExCheckedListBox in a light theme](../images/controls/checked-list-box-light.png)

# [Dark](#tab/dark)

![ExCheckedListBox in a dark theme](../images/controls/checked-list-box-dark.png)

---

## Windows looks

In the Windows 10 and Windows 11 looks the list draws the items itself, with check boxes like
[ExCheckBox](check-box.md). It repaints only the items under the mouse and raises `MouseMove` and `MouseLeave` like in
the system look.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the list like that Windows version. |
| `AccentColor`, `AccentForeColor` | Checked boxes in Windows 11 and their mark, box under the mouse in Windows 10. |
| `BorderColor` | Border of the check boxes in Windows 10. |
| `SquareBackColor` | Background of the check boxes. |
| `MarkColor` | Check mark in Windows 10, border of an unchecked box in Windows 11. |
| `FocusedBackColor` | Background of the focused row. |
| `DisabledForeColor` | Text of a disabled list. |

## Theme

`BoxBackColor` and `BoxForeColor` color the list and its check boxes, `BorderColor` the boxes and the focused row,
`MarkColor` the check marks and `AccentColor` with `AccentForeColor` the checked boxes. A list with a border gets
`BorderStyle.FixedSingle` and a 1 px border in `BorderColor` (`ExTools.SetBorderColor`), a list without a border stays
without one. `DarkScrollBars` switches the scroll bar.

## API

- <xref:ExControls.ExCheckedListBox>

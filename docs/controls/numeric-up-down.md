# ExNumericUpDown

`ExNumericUpDown` is a `NumericUpDown` that draws its border and the up-down buttons like Windows 10 or Windows 11 in any
colors.

# [System](#tab/system)

![ExNumericUpDown in the system look](../images/controls/numeric-up-down-system.png)

# [Light](#tab/light)

![ExNumericUpDown in a light theme](../images/controls/numeric-up-down-light.png)

# [Dark](#tab/dark)

![ExNumericUpDown in a dark theme](../images/controls/numeric-up-down-dark.png)

---

## Windows looks

In the Windows 10 and Windows 11 looks the control has a single border around the field and the spin buttons, like
Windows. The buttons are inside the border, have the same height and take the hover and pressed states from
`AccentColor`. In the Windows 11 look the border has rounded corners.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the control like that Windows version. |
| `AccentColor` | Spin buttons under the mouse and while pressed. |
| `BorderColor` | Border of the control. |
| `ArrowsColor` | Arrows on the up and down buttons. |

`HighlightColor` and `SelectedButtonColor` have no effect in the Windows looks.

## Theme

| Theme color | Used for |
| --- | --- |
| `BoxBackColor`, `BoxForeColor` | Background and text. |
| `BorderColor` | Border. |
| `ButtonForeColor` | Arrows. |
| `AccentColor` | Spin buttons under the mouse and while pressed. |

## API

- <xref:ExControls.ExNumericUpDown>

# ExCheckBox and ExRadioButton

`ExCheckBox` and `ExRadioButton` draw the box or circle like Windows 10 or Windows 11 in any colors, including the text of
a disabled control, which Windows draws in a fixed gray.

# [System](#tab/system)

![ExCheckBox and ExRadioButton in the system look](../images/controls/check-box-system.png)

# [Light](#tab/light)

![ExCheckBox and ExRadioButton in a light theme](../images/controls/check-box-light.png)

# [Dark](#tab/dark)

![ExCheckBox and ExRadioButton in a dark theme](../images/controls/check-box-dark.png)

---

## Windows looks

Both controls keep the whole API of `CheckBox` and `RadioButton`, including `CheckState.Indeterminate`, `TextAlign` and
`CheckAlign`. In the Windows 10 and Windows 11 looks they draw themselves:

- Windows 10: a square box and a circle with a 1 px border in `BorderColor` on `BoxBackColor` and a mark in `MarkColor`;
  under the mouse the border and the mark take `AccentColor`.
- Windows 11: a rounded box and a circle filled with `AccentColor` when checked, with the mark or the dot in
  `AccentForeColor`; an unchecked box has a border in a half-transparent `MarkColor`, the dot grows under the mouse.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the control like that Windows version. |
| `AccentColor`, `AccentForeColor` | Checked box and circle in Windows 11 and their mark, border and mark under the mouse in Windows 10. |
| `BorderColor` | Border of the box or circle in Windows 10. |
| `BoxBackColor` | Background of the box or circle. |
| `MarkColor` | Check mark, indeterminate square and radio mark in Windows 10, border of an unchecked box in Windows 11. |
| `DisabledForeColor` | Text and box of a disabled control. |

Every color property raises its own `…Changed` event. Both controls implement `ICheckableExControl`, whose box and text
`ExButtonRenderer.GetBoxAndTextRectangle` lays out by `CheckAlign`, `TextAlign` and `RightToLeft`.

## Theme

| Theme color | `ExCheckBox` | `ExRadioButton` |
| --- | --- | --- |
| `AccentColor`, `AccentForeColor` | Checked box and its mark. | Checked circle and its dot. |
| `BorderColor` | Border of the box. | |
| `MarkColor` | Check mark. | Border of the circle and the mark. |
| `BoxBackColor` | Background of the box. | |
| `PanelBackColor` | | Background of the circle. |

The text keeps `ForeColor`, which the control inherits from its parent.

## API

- <xref:ExControls.ExCheckBox>
- <xref:ExControls.ExRadioButton>
- <xref:ExControls.Controls.ICheckableExControl>

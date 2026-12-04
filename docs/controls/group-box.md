# ExGroupBox

`ExGroupBox` is a `GroupBox` that draws its border with its own color, thickness and dash style, and the text of a
disabled group box in its own color.

# [System](#tab/system)

![ExGroupBox in the system look](../images/controls/group-box-system.png)

# [Light](#tab/light)

![ExGroupBox in a light theme](../images/controls/group-box-light.png)

# [Dark](#tab/dark)

![ExGroupBox in a dark theme](../images/controls/group-box-dark.png)

---

## Windows looks

In the Windows 10 and Windows 11 looks the caption is where Windows draws it: the text starts 6 px from the left and the
border line is interrupted from 8 px to the end of the text.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the group box like that Windows version. |
| `BorderColor`, `BorderThickness` | Border of the group. |
| `BorderStyle` | Dash style of the border (`DashStyle`). |
| `DisabledForeColor` | Text of a disabled group box. |

The `LineDrawing` event gets the `Pen` of the border before it is drawn, so the application can change it further.

## Theme

The group box applies the theme to its child controls first, then takes `PanelBackColor` and `PanelForeColor` and a
1 px border in `BorderColor`.

## API

- <xref:ExControls.ExGroupBox>, <xref:ExControls.LinePenEventArgs>

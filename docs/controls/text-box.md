# ExTextBox

`ExTextBox` is a `TextBox` that draws its border like a Windows 10 or Windows 11 text box in any colors, has its own
colors when disabled and shows a hint text in an empty box.

# [System](#tab/system)

![ExTextBox in the system look](../images/controls/text-box-system.png)

# [Light](#tab/light)

![ExTextBox in a light theme](../images/controls/text-box-light.png)

# [Dark](#tab/dark)

![ExTextBox in a dark theme](../images/controls/text-box-dark.png)

---

## Hint text

`HintText` is shown in `HintForeColor` while the box is empty and doesn't have focus, in every look. Unlike
`TextBox.PlaceholderText` it also works in a window with `WS_EX_COMPOSITED`, which `ExForm` uses by default: an empty
`TextBox` with `PlaceholderText` repaints such a window endlessly.

## Windows looks

In the Windows 10 look the box has a 1 px border in `BorderColor`, darker under the mouse and in `AccentColor` with
focus; the border keeps at least a 2:1 contrast with the background. In the Windows 11 look the sides and the top are
nearly invisible and the bottom line is darker, like in Windows: the strokes are shades of the text color over the
background, with focus the bottom line is a 2 px line in `AccentColor`.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the box like that Windows version. |
| `AccentColor` | Border (Windows 10) or bottom line (Windows 11) with focus. |
| `BorderColor`, `BorderThickness` | Border of the box in the Windows 10 look. |
| `DisabledBackColor`, `DisabledForeColor` | Colors of a disabled box. |
| `UseDarkScrollBar` | Dark scroll bars of a multiline box. |

`HighlightColor` and `DisabledBorderColor` replace the accent and the disabled border only for a box without its own
colors; the looks derive them from `AccentColor` and the colors of the box.

## Theme

| Theme color | Used for |
| --- | --- |
| `BoxBackColor`, `BoxForeColor` | Background and text, also in the system look. |
| `BorderColor` | Border in the Windows 10 look. |
| `AccentColor` | Border or bottom line with focus. |
| `PanelBackColor` | Background of a disabled box. |
| `DarkScrollBars` | Scroll bars of a multiline box. |

## Example

```csharp
var search = new ExTextBox { HintText = "Search…", HintForeColor = Color.Gray };
```

## API

- <xref:ExControls.ExTextBox>

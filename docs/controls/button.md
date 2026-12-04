# ExButton and ExDropDownButton

`ExButton` is a `Button` that draws itself like a Windows 10 or Windows 11 button in any colors, with the hover,
pressed and default states in the accent color. `ExDropDownButton` adds a drop-down menu.

# [System](#tab/system)

![ExButton and ExDropDownButton in the system look](../images/controls/button-system.png)

# [Light](#tab/light)

![ExButton and ExDropDownButton in a light theme](../images/controls/button-light.png)

# [Dark](#tab/dark)

![ExButton and ExDropDownButton in a dark theme](../images/controls/button-dark.png)

---

## Windows looks

In the Windows 10 and Windows 11 looks the button is flat (`FlatStyle.Flat`) and draws the shape of the Win32 button of
that Windows version: square with a 2 px accent border of the default button in Windows 10, rounded with a darker
bottom edge in Windows 11. The hover and pressed states come from `AccentColor`, as in Windows. A system button color
(`SystemColors.Control` or `SystemColors.ButtonFace`) draws the button face of the Windows version, `BackColor` keeps
returning the system color.

The text of a disabled button is `ForeColor` faded towards `BackColor` (`DisabledForeColor`), so it stays readable on a
dark background, where Windows draws it almost black. In the system look the button keeps its designed `FlatStyle` and
Windows draws it.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the button like that Windows version. |
| `AccentColor` | Border of the default button, hover and pressed states. |
| `ExFlatAppearance.BorderColor` | Border of the button; empty is a shade between the background and the text. |
| `ExFlatAppearance.BorderSize` | Width of the border in the Windows 10 look; the Windows 11 look always has a 1 px rounded border. |
| `ExFlatAppearance.MouseOverBackColor`, `MouseDownBackColor` | Background under the mouse and while pressed. |
| `ExFlatAppearance.MouseOverBorderColor`, `MouseDownBorderColor`, `FocusBorderColor` | Border under the mouse, while pressed and with focus. |
| `DisabledForeColor` | Text color of a disabled button in the Windows looks (read only). |

The colors of `ExFlatAppearance` except the border only override a state; an empty color keeps the state derived from
the accent color. `ExFlatAppearance.BorderColor` returns the original color also while the hover, pressed or focus color
is shown.

## Drop-down menu

`ExDropDownButton.DropDownMenu` is a `ContextMenuStrip` that opens under the button on a left click, or under the cursor
with `ShowMenuUnderCursor`. The arrow is the chevron of the look in its own `ArrowColor` and `DisabledArrowColor`. The
theme of the button applies to the menu too, if a handler for `ContextMenuStrip` is registered.

## Theme

| Theme color | Used for |
| --- | --- |
| `ButtonBackColor`, `ButtonForeColor` | Background and text, the arrow of `ExDropDownButton`. |
| `BorderColor` | Border. |
| `AccentColor` | Border of the default button, hover and pressed states. |

## Example

```csharp
var export = new ExDropDownButton { Text = "Export", DropDownMenu = exportMenu };
ExThemer.Apply(export, darkTheme);
```

## API

- <xref:ExControls.ExButton>, <xref:ExControls.ExFlatButtonAppearance>
- <xref:ExControls.ExDropDownButton>

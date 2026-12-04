# ExMaskedTextBox

`ExMaskedTextBox` is a `MaskedTextBox` that draws its border like a Windows 10 or Windows 11 text box in any colors.

# [System](#tab/system)

![ExMaskedTextBox in the system look](../images/controls/masked-text-box-system.png)

# [Light](#tab/light)

![ExMaskedTextBox in a light theme](../images/controls/masked-text-box-light.png)

# [Dark](#tab/dark)

![ExMaskedTextBox in a dark theme](../images/controls/masked-text-box-dark.png)

---

## Windows looks

The box draws its frame like [ExTextBox](text-box.md): a border in `BorderColor` in the Windows 10 look, nearly
invisible sides with a darker bottom line in the Windows 11 look, and `AccentColor` with focus.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the box like that Windows version. |
| `AccentColor` | Border (Windows 10) or bottom line (Windows 11) with focus. |
| `BorderColor`, `BorderThickness` | Border of the box in the Windows 10 look. |

`Mask`, `PromptChar`, `ValidatingType` and the rest of the `MaskedTextBox` API work as usual.

## Theme

`BoxBackColor` and `BoxForeColor` color the box, `BorderColor` the border in the Windows 10 look and `AccentColor` the
border or bottom line with focus.

## API

- <xref:ExControls.ExMaskedTextBox>

# ExRichTextBox

`ExRichTextBox` is a `RichTextBox` that draws its border in its own color, highlighted under the mouse and with focus,
and has its own colors when disabled. The formatting of the text works as in `RichTextBox`.

# [System](#tab/system)

![ExRichTextBox in the system look](../images/controls/rich-text-box-system.png)

# [Light](#tab/light)

![ExRichTextBox in a light theme](../images/controls/rich-text-box-light.png)

# [Dark](#tab/dark)

![ExRichTextBox in a dark theme](../images/controls/rich-text-box-dark.png)

---

## Windows looks

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the border like that Windows version. |
| `BorderColor`, `BorderThickness` | Border of the box. |
| `HighlightColor` | Border under the mouse and with focus. |
| `DisabledBorderColor`, `DisabledBackColor`, `DisabledForeColor` | Colors of a disabled box. |
| `BorderStyle` | Border in the system look. In the Windows looks the native border is `None`, the value is kept for the system look. |

## Theme

| Theme color | Used for |
| --- | --- |
| `BoxBackColor`, `BoxForeColor` | Background and text. |
| `BorderColor` | Border. |
| `HighlightBackColor` | Border under the mouse and with focus. |
| `ButtonBackColor` | Border of a disabled box. |
| `PanelBackColor` | Background of a disabled box. |
| `DarkScrollBars` | Scroll bars. |

A box without a border in the design stays in the system look, so it doesn't get a border, and takes only the colors of
the theme. A box designed with a Windows look keeps it also in a theme with the system look.

Changing `ForeColor` recolors text without its own color and RichTextBox records it in its undo history, so apply the
theme before formatting the text or format it again afterwards.

## API

- <xref:ExControls.ExRichTextBox>

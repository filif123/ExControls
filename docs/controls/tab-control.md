# ExTabControl

`ExTabControl` is a `TabControl` that draws the tab headers and the border like Windows 10 or Windows 11 in its own
colors for the normal, active and highlighted tabs, and can cancel the change of the selected tab.

# [System](#tab/system)

![ExTabControl in the system look](../images/controls/tab-control-system.png)

# [Light](#tab/light)

![ExTabControl in a light theme](../images/controls/tab-control-light.png)

# [Dark](#tab/dark)

![ExTabControl in a dark theme](../images/controls/tab-control-dark.png)

---

## Windows looks

In the Windows 10 and Windows 11 looks the control draws the tab headers and the border of the pages itself; the header
of the selected tab uses `ActiveHeaderBackColor` and `ActiveHeaderForeColor`.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the tabs like that Windows version. |
| `HeaderBackColor`, `HeaderForeColor` | Headers of inactive tabs. |
| `ActiveHeaderBackColor`, `ActiveHeaderForeColor` | Header of the selected tab. |
| `HighlightBackColor`, `HighlightForeColor` | Header under the mouse. |
| `BorderColor`, `BorderThickness` | Border of the tab pages. |

## Changing the tab

`SelectedIndexChanging` occurs before another tab is selected. Its `TabPageChangeEventArgs` can cancel the change, for
example while the current page has invalid input.

## Theme

The tab control applies the theme to its pages and their controls first.

| Theme color | Used for |
| --- | --- |
| `PanelBackColor`, `PanelForeColor` | Pages and the header of the selected tab. |
| `BoxBackColor`, `BoxForeColor` | Headers of inactive tabs. |
| `ButtonBackColor`, `ButtonForeColor` | Header under the mouse. |
| `BorderColor` | Border. |

## API

- <xref:ExControls.ExTabControl>, <xref:ExControls.TabPageChangeEventArgs>

# Themes

A theme is an `ExTheme` object: the look of the controls and a palette of colors that the controls of a form take over.
Ex* controls apply it themselves, standard WinForms controls through handlers that the application registers in
`ExThemer`.

## Looks

`ExTheme.Look` decides how Ex* controls are drawn:

| Look | Drawing |
| --- | --- |
| `ExLook.System` | Windows draws the controls with its visual styles; the custom colors are not used. Boxes, lists, trees and labels still take the box and label colors, so a dark palette with controls drawn by Windows works too. |
| `ExLook.Windows10` | The controls draw themselves like Win32 controls of Windows 10 in the colors of the theme: square buttons and check boxes, a 2 px accent border of the default button. |
| `ExLook.Windows11` | The controls draw themselves like Win32 controls of Windows 11 in the colors of the theme: rounded buttons with a darker bottom edge, check boxes and radio buttons filled with the accent color, text boxes with a bottom line. |

The default of `ExTheme.Look` is `ExTools.WindowsLook`, the look of the running Windows version. With the default
colors of `ExTheme`, which are the system colors, the Windows 10 and Windows 11 looks match the controls drawn by that
Windows version. The difference shows in a custom palette: Windows draws its controls light also in a dark application,
the Windows looks keep their shapes in any colors.

# [System colors](#tab/system)

![The Windows 10 and Windows 11 looks with the default colors of ExTheme](../images/controls/looks-system.png)

# [Light](#tab/light)

![The Windows 10 and Windows 11 looks in a light theme](../images/controls/looks-light.png)

# [Dark](#tab/dark)

![The Windows 10 and Windows 11 looks in a dark theme](../images/controls/looks-dark.png)

---

A control has its own `Look` property too, `ExLook.System` by default. A theme with a Windows look gives that look to
every Ex* control, a theme with the system look returns each control to the look it had in the design. Without a theme
a control keeps the look set in the designer.

## The palette

| Property | Used for |
| --- | --- |
| `DarkScrollBars` | Scroll bars in the dark Windows theme (`DarkMode_Explorer`). |
| `PanelBackColor`, `PanelForeColor` | Panels, forms, menus and group boxes. |
| `BoxBackColor`, `BoxForeColor` | Text boxes, lists, combo boxes, drop-down lists and grids. |
| `ButtonBackColor`, `ButtonForeColor` | Buttons, combo boxes to pick from, tab headers and headers of grids. |
| `BorderColor` | Borders of boxes, buttons and tab pages. |
| `HighlightBackColor`, `HighlightForeColor` | Selected items of lists, trees and drop-down lists. |
| `AccentColor`, `AccentForeColor` | The default button, the hover and pressed states, checked check boxes and radio buttons (Windows 11) and the focus border or line of text boxes; the fore color draws the check mark and the dot on the accent. |
| `MarkColor` | Check marks and radio marks on the box color and week numbers of the calendar. |
| `LabelForeColor` | Labels. |
| `TodayText` | Text of the Today button of the calendar, `null` keeps the default one. |

A button color that is a system color (`SystemColors.Control` or `SystemColors.ButtonFace`) draws the button face of
the Windows version, so `new ExTheme()` looks like Windows. A dark theme sets all colors and `DarkScrollBars`; a light
theme can keep the scroll bars.

The default accent is the accent of Win32 controls in Windows 11 (#0067C0), which Windows uses on a light background
whatever accent color the user chose. In dark mode Windows uses a light accent with a dark mark, for example #60CDFF with
black.

## Applying a theme

`ExThemer.Apply(controls, theme)` walks a collection of controls, usually `form.Controls`:

- a control that implements `IThemeable` (all Ex* controls) applies the theme itself, including its child controls;
- any other control is passed to the handler registered for its type or the nearest base type;
- a control without a handler stays as it is and its child controls are not visited;
- the context menu of a control (`ContextMenuStrip`) gets the theme too, if a handler for its type exists.

`ExThemer.Apply(control, theme)` does the same for a single control. The form itself isn't part of its `Controls`
collection, set its `BackColor`, `ForeColor` and `ExForm.DarkTitleBar` (or `TitleBarBackColor`) yourself.

Apply a theme again whenever it changes, for example after the user switches between a light and a dark theme. Forms
opened later need it too, so apply it in their constructor or `OnLoad`.

## Handlers for standard controls

`ExThemer.Register<T>` registers a handler for controls of type `T` and its derived types that have no handler of their
own. Register the handlers once at startup, before the first form is shown:

```csharp
ExThemer.Register<DataGridView>((grid, theme) =>
{
    var cells = grid.DefaultCellStyle;
    ExThemer.KeepDefaults(grid, theme, nameof(grid.BackgroundColor), nameof(grid.GridColor));
    ExThemer.KeepDefaults(cells, theme, nameof(cells.BackColor), nameof(cells.ForeColor),
        nameof(cells.SelectionBackColor), nameof(cells.SelectionForeColor));
    if (theme.Look == ExLook.System)
        return;

    grid.BackgroundColor = theme.BoxBackColor;
    grid.GridColor = theme.BorderColor;
    cells.BackColor = theme.BoxBackColor;
    cells.ForeColor = theme.BoxForeColor;
    cells.SelectionBackColor = theme.HighlightBackColor;
    cells.SelectionForeColor = theme.HighlightForeColor;
});

ExThemer.Register<SplitContainer>((split, theme) =>
{
    ExThemer.Apply(split.Panel1.Controls, theme);
    ExThemer.Apply(split.Panel2.Controls, theme);
    split.BackColor = theme.PanelBackColor;
    split.ForeColor = theme.PanelForeColor;
});
```

A handler of a container calls `ExThemer.Apply` on its child controls **before** it changes its own colors. A child
control that inherits `BackColor` or `ForeColor` from its parent would otherwise see the theme color as its original
value: a `DataGridView` even copies an inherited `ForeColor` into its cell style, and `KeepDefaults` would then restore
the theme color instead of the system one.

`ExThemer.Register` replaces a handler registered earlier for the same type, so an application can override a default
handler of a shared library.

## Returning to the system look

A theme with `Look = ExLook.System` lets Windows draw the Ex* controls again. The controls then look as if they never had
a theme, because they keep the properties the theme changes.

Handlers of standard controls do the same with `ExThemer.KeepDefaults(target, theme, propertyNames)`. Call it before
the handler changes the properties:

- on the first call it remembers the current values of the properties;
- with `Look = ExLook.System` it restores them in the given order. A property that wasn't set (inherited from the parent
  or default) is reset, so it inherits again.

`KeepDefaults` works on any object, also on a `DataGridViewCellStyle` or an `ExFlatButtonAppearance`. A property name
that the object doesn't have throws `ArgumentException`.

## High contrast

A Windows contrast theme (Settings → Accessibility → Contrast themes) wins over the application themes. While it is on,
`ExThemer.Apply` applies `ExTheme.CreateHighContrast()` instead of the given theme: the system look, the system colors
of the contrast theme, borders in `SystemColors.WindowFrame`, the accent in `SystemColors.Highlight` and no dark scroll
bars. Handlers registered through `ExThemer.Register<T>` get this theme too, so a handler that returns to the system
colors for `ExLook.System` works in high contrast without a change.

`ExThemer` remembers the themes it applied. When the user turns a contrast theme on or off, it applies them again and
then raises `ExThemer.HighContrastChanged`, so the application can restyle what it themes by itself:

```csharp
ExThemer.HighContrastChanged += (_, _) =>
{
    var theme = ExThemer.IsHighContrast ? ExTheme.CreateHighContrast() : currentTheme;
    mainForm.BackColor = theme.PanelBackColor;
    mainForm.ForeColor = theme.PanelForeColor;
};
```

An application that has to keep its own colors in high contrast sets `ExThemer.FollowHighContrast = false`.

## Borders and scroll bars

Two extension methods in `ExTools` help with standard controls:

- `control.SetBorderColor(color)` draws the 1 px border of a control with `BorderStyle.FixedSingle` (`ListBox`,
  `TreeView`, `CheckedListBox`, `RichTextBox`) in the given color, like the border of `ExTextBox` in the Windows looks.
  `null` restores the system border. The color stays after the handle is recreated and appears also in `DrawToBitmap`.
- `control.SetDarkScrollBars(dark)` turns the dark scroll bars of a control on or off. Turning them off restores the
  default theme only on controls that had the dark scroll bars.

In the Windows looks a standard control with a border should get a border in the theme color; a control without a border
in the design stays without one.

## Themes of your own controls

A user control or a custom control can style itself by implementing `IThemeable`:

```csharp
public class StatusPanel : UserControl, IThemeable
{
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.Apply(Controls, theme);
        ExThemer.KeepDefaults(this, theme, nameof(BackColor), nameof(ForeColor));
        if (theme.Look == ExLook.System)
            return;

        BackColor = theme.PanelBackColor;
        ForeColor = theme.PanelForeColor;
    }
}
```

`ExThemer` calls `ApplyTheme` instead of a registered handler, so the control decides how its child controls are styled.

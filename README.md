# ExControls
Extended controls for Windows Forms with dark mode themes and a custom title bar.

**Documentation: [filif123.github.io/ExControls](https://filif123.github.io/ExControls/)**

ExControls extends the classic WinForms controls so that an application can draw them in its own colors, for example in
a dark theme, and adds controls that WinForms lacks. The library was originally created for the dark mode of the
GVDEditor program.

## Features
* Ex* versions of the common WinForms controls (`ExButton`, `ExComboBox`, `ExTextBox`, `ExTreeView`, `ExTabControl`…)
  that draw themselves like Windows 10 or Windows 11 controls in the colors of a theme, also when disabled, or let
  Windows draw them.
* Themes: an `ExTheme` palette and look that `ExThemer` applies to Ex* controls and, through registered handlers, to any
  other control. Windows contrast themes win over the application theme.
* `ExForm` with a custom title bar (`ExTitleBar`) that hosts the main menu, and the caption colors, corners and backdrop
  of Windows 11.
* `ExDockManager`: dockable tool panels like Visual Studio with docking guides, auto-hide, floating windows and a saved
  layout.
* `ExOptionsView`: a settings window with a searchable tree of pages.
* `ExCalendar` and `ExDateTimePicker` drawn by the library, `ExMessageBox` in the theme colors, undo/redo history with an
  action chooser.
* Support for the Visual Studio designer in .NET Framework and .NET projects.

## Installation
```
dotnet add package ExControls
```

The package targets .NET Framework 4.8, .NET 8 and .NET 10 on Windows.

## Quick start
```csharp
var dark = new ExTheme
{
    DarkScrollBars = true,
    PanelBackColor = Color.FromArgb(43, 45, 48),
    PanelForeColor = Color.FromArgb(223, 225, 229),
    BoxBackColor = Color.FromArgb(30, 31, 34),
    BoxForeColor = Color.FromArgb(223, 225, 229),
    // ...
};

ExThemer.Apply(form.Controls, dark);   // Ex* controls draw themselves like Windows 10/11 controls in the theme colors
form.BackColor = dark.PanelBackColor;
form.DarkTitleBar = true;
```

See [Getting started](https://filif123.github.io/ExControls/v3/articles/getting-started.html),
[Themes](https://filif123.github.io/ExControls/v3/articles/themes.html),
[Controls](https://filif123.github.io/ExControls/v3/controls/index.html) and the
[API reference](https://filif123.github.io/ExControls/v3/api/index.html). What changed in each version is in
[Changes](https://filif123.github.io/ExControls/v3/changes.html).

## Contributing
Building, the designer extension, toolbox icons, the documentation and releases are described in
[CONTRIBUTING.md](https://github.com/filif123/ExControls/blob/main/CONTRIBUTING.md).

## License
MIT, see [LICENSE](https://github.com/filif123/ExControls/blob/main/LICENSE). Toolbox icons come from .NET Windows Forms and Fluent UI System Icons (both MIT), see
[THIRD-PARTY-NOTICES.md](https://github.com/filif123/ExControls/blob/main/THIRD-PARTY-NOTICES.md).

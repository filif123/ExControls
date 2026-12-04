---
_layout: landing
title: Extended controls for Windows Forms
---

# ExControls

Extended controls for Windows Forms with dark mode themes and a custom title bar.

ExControls extends the classic WinForms controls so that an application can draw them like Windows 10 or Windows 11
controls in its own colors, for example in a dark theme, and adds controls that WinForms lacks: a dock manager with tool panels like Visual Studio, an options
view with a searchable tree of pages, a calendar and a date picker drawn by the library, a message box in the theme
colors and a custom title bar with the main menu. The library was created for the dark mode of the GVDEditor program.

# [System](#tab/system)

![A form with ExTitleBar and Ex controls in the system look](images/controls/form-system.png)

# [Light](#tab/light)

![A form with ExTitleBar and Ex controls in a light theme](images/controls/form-light.png)

# [Dark](#tab/dark)

![A form with ExTitleBar and Ex controls in a dark theme](images/controls/form-dark.png)

---

```
dotnet add package ExControls
```

The package targets .NET Framework 4.8, .NET 8 and .NET 10 on Windows.

## Where to start

- [Getting started](articles/getting-started.md) installs the package, places the controls and applies a theme.
- [Themes](articles/themes.md) explains the looks, `ExTheme`, `ExThemer`, high contrast and how to style standard
  WinForms controls.
- [Controls](controls/index.md) lists every control with what it adds over the WinForms control.
- [Custom title bar](articles/title-bar.md) and [Dock manager](articles/dock-manager.md) describe the two biggest
  additions.
- [API reference](api/index.md) is generated from the XML documentation of the library.
- [Undo and redo](articles/undo-redo.md) covers the history components, [.NET Framework and .NET](articles/frameworks.md)
  the differences between the builds of the package.
- [Changes](changes.md) lists what changed in each version and how to migrate.

## License

MIT. Toolbox icons come from .NET Windows Forms and Fluent UI System Icons (both MIT), see
[THIRD-PARTY-NOTICES.md](https://github.com/filif123/ExControls/blob/main/THIRD-PARTY-NOTICES.md).

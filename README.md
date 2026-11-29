# ExControls
Extended controls for Windows Forms.

This library features extensions over some of the classic controls, most of which expand their ability to customize visuals and colors. The ExControls library was originally created as part of the GVDEditor program for the dark mode of the graphical interface.

These controls have been extended:
* Button (also with a drop-down menu, `ExDropDownButton`)
* CheckBox (also its variant in DataGridView)
* CheckedListBox
* ComboBox (also its variant in ToolStrip and DataGridView)
* Form (`ExForm` with a custom title bar, see below)
* GroupBox
* Label (text color of a disabled label)
* ListBox
* MaskedTextBox
* NumericUpDown
* PropertyGrid (search in the properties, access to the buttons of its toolbar)
* RadioButton
* RichTextBox
* TabControl
* TableLayoutPanel (cell borders)
* TextBox (`HintText`, a placeholder text that also works in a composited window)
* TreeView (hidden nodes, Explorer theme)

These controls have been added:
* Calendar and DateTimePicker (`ExCalendar`, `ExDateTimePicker`) drawn completely by the library, `ExDateTimePicker`
  with the same API as `DateTimePicker`
* ColorSelector (shows a color, a click opens a color dialog)
* DockManager (dockable tool panels like Visual Studio or Rider, see [Dock manager](#dock-manager))
* LineSeparator
* MessageBox (`ExMessageBox`, a message box in the theme colors)
* OptionsView (settings window with a searchable tree of pages like Visual Studio)
* TitleBar (custom title bar of `ExForm` with the main menu, see below)
* Undo/Redo action chooser (list of actions to undo or redo, also as a ToolStrip drop-down)

These components have been added:
* UndoRedoManager and BackwardForwardProvider (history of undo/redo and back/forward commands)

These components have been extended:
* FolderBrowserDialog (.NET Framework only, the folder dialog of Windows Vista and newer)

## Themes
`ExTheme` is a color palette. Ex* controls implement `IThemeable` and style themselves, `ExThemer.Apply(form.Controls, theme)`
applies the theme to a form. Other controls (DataGridView, ToolStrip…) are styled by handlers the application registers
with `ExThemer.Register<T>`.

## Dock manager
`ExDockManager` lays out a window into the main content (`Document`) and tool panels (`ExDockPanel`) docked to the
left, right, top or bottom. Left and right zones span the full height, top and bottom ones lie between them; a zone
splits into nested rows and columns of groups, more panels in one group are tabs. The user resizes zones and groups with
splitters, hides a panel (×), collapses its group to the strip at the edge (pin, the panel slides out on a click) and
drags the caption (whole group) or a tab (one panel) with docking guides like in Visual Studio: a compass over a group
adds a tab (center) or splits the group (arrows), a compass over the document splits the document (the panel takes
only the height or width of the document, not the whole side), the guides at the edges add a column or row at the outer
edge of the zone; out of the guides it becomes a floating window (`AllowFloating`). The guides at the edges stay
visible, a compass near an edge moves away from them and stays while the cursor is on it. Panels are identified by
`Key`; the layout is saved as a single-line XML string with sizes in logical pixels:

```csharp
var dock = new ExDockManager { Dock = DockStyle.Fill, Strings = new ExDockStrings { Hide = "Skryť" /* ... */ } };
Controls.Remove(content);
dock.Document.Controls.Add(content);          // main content of the window
Controls.Add(dock);
dock.BringToFront();                          // Fill after the docked tool strips

var errors = new ExDockPanel("errors", "Error List");
errors.Controls.Add(new ErrorListView { Dock = DockStyle.Fill });
dock.AddPanel(errors, ExDockSide.Bottom);     // AddPanel(panel, tabWith) adds a tab
dock.AddPanel(output, errors, ExDockSide.Right); // splits the group of errors, output on its right
dock.SetZoneSize(ExDockSide.Bottom, 180);
dock.HidePanel(errors);                       // shown later by ShowPanel(errors)
dock.LoadLayout(settings.DockLayout);         // after adding all panels; empty = keep, invalid = FormatException
// ...
settings.DockLayout = dock.SaveLayout();
```

The manager owns its panels (disposing it disposes the hidden ones too), applies a theme to the document and to all
panels (`IThemeable`) and raises `PanelStateChanged` (e.g. for a checked menu item), `PanelClosing` (the user hides a
panel, can be cancelled) and `ActivePanelChanged`. `ShowPanel`, `HidePanel`, `DockPanel`, `FloatPanel` and
`SetAutoHide` change the layout from code. The manager is created in code (it is not in the toolbox).

## Custom title bar
`ExTitleBar` placed directly on an `ExForm` replaces the system caption like in JetBrains Rider or Visual Studio: window
icon, form text, window buttons and controls such as the main `MenuStrip` in between. The system frame stays (shadow,
Aero Snap, Snap Layouts, animations).

* Works on Windows 10+ with any `FormBorderStyle` except `None` (there the title bar is a plain panel). Window buttons
  and the icon follow `ControlBox`, `MinimizeBox`, `MaximizeBox`, `HelpButton`, `ShowIcon` and tool windows like the
  system caption.
* An active window shows the accent color when Windows shows it on title bars ("Show accent color on title bars and
  window borders"). `ExForm.TitleBarBackColor` and `TitleBarForeColor` take precedence. Tool strips in the title bar
  get a transparent background and the caption text color, other controls keep their colors.
* `ExForm.TitleBarBackColor` and `TitleBarForeColor` color the title bar,
  `TitleBarBorderColor` and `CornersType` work as with the system caption, `FormStyle` (Mica…) shows only in the
  system caption.
* The designer shows the form without the system caption and frame, at runtime the window has the system frame only on
  the left, right and bottom. The designed `ClientSize` is the same in both; DPI scaling scales it without the caption.
* A `MenuStrip` in the title bar collapses into one button (☰) at runtime when its items don't fit
  (`ExTitleBar.CollapseMenu`); the items move under the button, other items of the menu stay.
* Empty parts of tool strips placed directly in the title bar drag the window. In an inactive window their items
  are dimmed through `ForeColor` - a renderer that picks the text color itself won't show it.
* `ExForm.UseCompositedPainting` (`WS_EX_COMPOSITED`, on by default): an empty `TextBox` with `PlaceholderText`
  repaints such a form endlessly - use `ExTextBox.HintText`.

## Changes in 2.1
* `ExDockManager` and `ExDockPanel` (namespace `ExControls.Docking`): dockable tool panels with docking guides,
  auto-hide, floating windows and a saved layout.
* `ExThemer.KeepDefaults` keeps the properties a theme changes and restores them for the system style, so Ex* controls
  switched back from the custom style look like controls that never had it.
* `ExTools.SetBorderColor` draws a 1 px border in the theme color on list boxes, checked list boxes and tree views (also
  in `DrawToBitmap`).
* `ExButton.DisabledForeColor` sets the text color of a disabled button in the custom style.
* `ExOptionsView.SearchHighlightColor` and `ExOptionsPanel.HighlightMatches` highlight the options matching the search.
* `ExForm` defaults to `FormStyle.Auto` and keeps the system caption color; `FormStyle.Default` made the active caption
  black in dark mode.
* `ExCheckedListBox` repaints only the items under the mouse instead of the whole list and raises `MouseMove` and
  `MouseLeave` in the custom style too.

## Breaking changes in 2.0
* `System.Linq.Enumerable` extensions renamed to `ExEnumerable`, `IsExternalInit` polyfill is internal.
* Removed unused theming experiments (`ExStyle`, `ExStyleManager`, `IStylable`, `ExApplication`, `ExAppTheme`…) and the
  unfinished `ExFormDesigner` (replaced by `ExTitleBar`).
* `ExTools.SetTitlebarAndBorderColor(IntPtr, ...)` no longer swaps the text and border colors (wrong DWM attribute
  numbers, the `Form` overload compensated them).
* `ExForm.DarkTitleBar` and `TitleBarBackColor` no longer reset each other (the caption color takes precedence), empty
  title bar colors restore the system colors also after the form is shown.

## How to install?
```
dotnet add package ExControls
```

## Development

### Designer extension
The .NET WinForms designer runs out of process and loads custom type editors only from NuGet packages, from
`Design/WinForms` next to the referenced assembly. The `ExControls` package contains the extension in
`lib/<tfm>/Design/WinForms` (`dotnet pack ExControls/ExControls.csproj -c Release` restores and builds it, XML
documentation is packed too). For a project reference, `ExControls.Designer.Package` builds
`artifacts/packages/ExControls.Designer.<version>.nupkg`; projects that design forms with ExControls import
`ExControls.Designer.targets` next to their `ExControls` project reference.

### After changing ExControls
The designer loads `ExControls.dll` from the build output: build the solution and open the form again (if the designer
still shows the old controls, restart Visual Studio).

Increase `ExControlsDesignerVersion` in `ExControls.Designer.targets`, build the solution and restart Visual Studio when
* the version of ExControls changes (`<Version>` in `ExControls.csproj` and `AssemblyVersion` in `Properties/AssemblyInfo.cs`
  always together) - the server part of the package is bound to it,
* `ExControls.Designer.Client`, `Server` or `Protocol` change, or the ExControls code they use (`ExControls.Editors`,
  `ExOptionsView` panels).

NuGet and Visual Studio cache the package by version, a package rebuilt with the same version is ignored. An outdated
package shows "Failed to launch the design tools server process" on every form.

### Toolbox icons
Icons are embedded `.ico` files in `ExControls/Toolbox`, assigned by `[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.<Name>.ico")]`.
The toolbox of .NET projects in Visual Studio looks the icon up only in the assembly of the control - an icon of a Windows
Forms control (`typeof(Button), "Button.bmp"`) shows the default component icon there, so controls derived from Windows
Forms use it only under `#if NETFRAMEWORK`. Each icon has a single 16x16 frame without semi-transparent pixels and,
like the Windows Forms icons, a 1 px `#F6F6F6` halo around dark strokes: the toolbox shows no image for a multi-size
icon, draws semi-transparent pixels with magenta edges and loses strokes that border transparency. `ToolboxBitmapTests`
checks all of it.

### Release
A tag `v<Version>` (`git tag v2.0.0`, `git push origin v2.0.0`) runs `.github/workflows/nuget.yml`: it checks that the
tag matches `<Version>` and `AssemblyVersion`, runs the tests and publishes the package with symbols to nuget.org
through Trusted Publishing, without an API key in the repository.

## License
MIT, see [LICENSE](https://github.com/filif123/ExControls/blob/main/LICENSE). Toolbox icons come from .NET Windows Forms and Fluent UI System Icons (both MIT), see
[THIRD-PARTY-NOTICES.md](https://github.com/filif123/ExControls/blob/main/THIRD-PARTY-NOTICES.md).

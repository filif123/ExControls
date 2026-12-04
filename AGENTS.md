# ExControls – agent guidelines

WinForms control library with dark mode support (the `ExControls` package on nuget.org, MIT license). The INISSTools programs use it through `ToolsCore`; Code comments are in Slovak without diacritics.

## Structure and rules

- Projects: `ExControls` (the library), `ExControls.Tests`, `ExControlsTester` (demo app), `ExControls.DocScreenshots` (screenshots for the documentation website), the out-of-process Visual Studio designer extension `ExControls.Designer.{Client,Server,Protocol,Package}` and `ExControls.Designer.targets` (delivers the extension to projects that use a `ProjectReference`).
- Targets net48 + net8 + net10 (net48-only code lives in `Compat/`); `ArgumentNullException.ThrowIfNull`, `[NotNull]` and `[AllowNull]` come from the polyfill in `Compat/` on net48 (not `#pragma`). `ExControls.Tests` runs on both net48 and net10. Win32 interop contains only the declarations that are used (`[DllImport]` because of net48).
- Theming: Ex* controls implement `IThemeable` (`Theming/`: `ExTheme`, `ExThemer`); a new Ex* control = `ApplyTheme`, a new standard control type = `ExThemer.Register<T>` (ToolsCore registers the handlers for standard controls), never a new `switch` branch. The look (`ExLook`: `System`, `Windows10`, `Windows11`) is separate from the colors: `ExTheme.Look` (default `ExTools.WindowsLook`) gives every Ex* control its look, a theme with `ExLook.System` returns the look of the design (`KeepDefaults(nameof(Look))`, `Look = ExThemer.ResolveLook(Look, theme)`); the shapes of the Windows looks are drawn by the internal renderers in `Rendering/` (`ExRenderer.For(look)`, `Windows10Renderer`, `Windows11Renderer`), the hover, pressed and focus states come from `AccentColor`. Boxes, lists, trees and labels take the box and label colors also with `ExLook.System` (ToolsCore schemes keep their colors with the Windows look of controls). In a Windows contrast theme `ExThemer` applies `ExTheme.CreateHighContrast()` (`FollowHighContrast`, `HighContrastChanged`). `DefaultStyle` and `UseSystemStyle` are obsolete (removed in 4.0) – new code uses `Look`. A container applies the theme to its child controls before changing its own colors – a `DataGridView` with an inherited `ForeColor` copies it into its cell style and `KeepDefaults` would remember the theme color as the original one. In the Windows looks a standard control with a border gets a 1 px border in the theme color through `ExTools.SetBorderColor` (`Tools/NonClientBorder` – subclass painting over the `FixedSingle` frame on `WM_NCPAINT` and `WM_PRINT`); a control without a border in the design stays without one. `ExMessageBox` dialogs get their icons through the `ExMessageBox.IconProvider` hook.
- `WFO1000` – mark public properties of custom controls with `[Browsable(false)] [DesignerSerializationVisibility(Hidden)]`.
- Dock manager (`Controls/Docking`): the layout (`DockLayoutEngine`), the zone tree (`DockTree` – insert beside a group or at the edge of a zone, normalize), the docking guides (`DockGuides`) and the saved layout (`DockLayoutXml`) are pure and tested without controls; `ExDockManager` keeps a model of zones with trees of splits and groups (`DockZone.Root`, `DockSplit`, `DockGroup`) plus the center zone whose tree holds the document (`DockDocumentNode`, groups docked next to the document keep their side in `HomeSide` for the auto-hide strip) and `SyncViews` maps it to the controls (group views, auto-hide popup, floating windows created only when the form is visible). Try it in `ExControlsTester` (Okno → Dock manager…); `DrawToBitmap` draws children in reverse z-order, so a screenshot harness draws the auto-hide popup separately.
- Toolbox icons are custom `.ico` files in `ExControls/Toolbox` referenced via `[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.<Name>.ico")]` – for .NET projects VS looks for the icon only in the control's own assembly, and a reference to a WinForms icon (`typeof(Button), "Button.bmp"`) shows the default one, so controls derived from WinForms controls keep it only under `#if NETFRAMEWORK`. Each icon has a single 16×16 image without semi-transparent pixels and, like the WinForms icons, a 1 px #F6F6F6 halo between dark pixels and transparency (multiple sizes = no image, semi-transparent pixels = pink edges, a line without the halo falls apart into dots in VS). A new toolbox control without an icon fails `ToolboxBitmapTests`; icon origins are listed in `THIRD-PARTY-NOTICES.md`.
- Out-of-process designer: an exception thrown in an attribute drops all attributes of that member; clicks in the designer arrive in `OnMouseDown`; editors live in the `ExControls.Designer` package (bump its version on every change); `MoveLockedAssembly` must not run during a design-time build.
- The library has no logging and no program UI texts – it reports errors through exceptions; texts a control has to show come from the application (`ExDockStrings`, `UndoRedoActionChooser.CountText`, `ExMessageBox.Button…Text`) with English defaults.
- Undo history: `UndoRedoManager.Undo/Redo(command)` include the given command (the action chooser shows it as the last one); try `ToolStripUndoRedoActionChooser` in `ExControlsTester` (Okno → Späť a znovu…).

## Publishing to nuget.org

Tag `v<Version>` → `.github/workflows/nuget.yml` (checks `<Version>` and `AssemblyVersion`, runs the tests, builds the package with `.snupkg` symbols, Trusted Publishing via `NuGet/login` – no API key, the nuget.org policy belongs to owner `filif123`); a published version can never be replaced, only unlisted. The package is produced only by `dotnet pack` (not by every build): it contains the XML documentation (from obj – it is not copied to the output of programs using a `ProjectReference`) and the designer extension in `lib/<tfm>/Design/WinForms` (the `BeforePack` target restores and builds it – the Server references ExControls, an inner build would create a cycle); `ProjectReference` consumers still get the extension through `ExControls.Designer.targets`.

## Documentation website

`docs/` is a [DocFX](https://dotnet.github.io/docfx/) website in English (like the README and the XML documentation), DocFX is a local tool (`dotnet-tools.json`). Guides are in `docs/articles`, pages of the controls in `docs/controls`, what changed in each version in `docs/changes.md`; the API reference is generated from the project and its XML documentation (`net10.0-windows`; `docs/api/*.yml` and `docs/_site` are not committed). `docs/template` adds the version picker and collapses the inherited members of API pages (`public/main.js`). A new control, a public API change or a release updates its page and `docs/changes.md` – the README only lists the features and links to the website, and it is the readme of the package on nuget.org (absolute links only). GitHub Pages serve the `gh-pages` branch: a folder per major version (`v2/`, `v3/`), `versions.json` for the picker and `index.html` redirecting to the newest stable version; `.github/workflows/docs.yml` publishes a release after `nuget.yml` (manually also a branch, an older version never replaces a newer one without `force`). A new major version changes the `v3/` links in `README.md`.

Screenshots of the control pages (`docs/images/controls/<scene>-system|light|dark.png`, committed) come from `ExControls.DocScreenshots` (`dotnet run --project ExControls.DocScreenshots -- --only <scene>`; scenes in `Scenes.cs`, theme handlers for standard and non-`IThemeable` Ex* controls in `ThemeHandlers.cs` – the same code as on the pages). It copies a `TopMost` borderless window from the screen: `PrintWindow` (even with `PW_RENDERFULLCONTENT`) drops parts painted in `OnPaint` (dashed `ExLineSeparator` lines, list items) and `DrawToBitmap` draws `RichTextBox` without text; an invisible focus button keeps focus cues out of the images. Run it at 96 DPI; a new control = a scene + a page with the System/Light/Dark tabs.

## Commands

```bash
dotnet build ExControls.slnx -nologo -v q
dotnet test ExControls.Tests/ExControls.Tests.csproj    # net48 and net10
dotnet pack ExControls/ExControls.csproj -c Release     # package into artifacts/
dotnet tool restore && dotnet docfx docs/docfx.json --warningsAsErrors   # website into docs/_site (--serve on :8080)
```

## Common rules

- `Directory.Build.props`: `TreatWarningsAsErrors`, `Nullable`, `ImplicitUsings`, `AnalysisLevel latest-recommended` – the build must not produce a single warning; intentionally disabled rules live only there (`NoWarn` with a reason). Fix warnings in code; an exceptional suppression goes directly on the reported member (`[SuppressMessage(..., Justification = ...)]`).
- One top-level type per file (nested types may stay); put several related files into their own folder.
- Do not launch the GUI from Bash – the user verifies it manually.
- Tests use MSTest, methods are named `Area_WhatItVerifies` (in Slovak, e.g. `Oblast_CoOveruje`).
- Scripts: save generators as files (a bash heredoc mangles `\\` and `\n`); no diacritics in `.ps1` files.

## Commits (Conventional Commits)

Commit only when asked. Messages follow [Conventional Commits](https://www.conventionalcommits.org/): `<type>(<scope>): <description>`.

- Type: `feat`, `fix`, `refactor`, `perf`, `docs`, `test`, `build` (projects, packages), `ci` (workflows), `style`, `chore`, `revert`.
- Scope is optional, lowercase, named after the control or area (e.g. `button`, `options-view`, `theming`, `designer`, `toolbox`).
- Description in English, imperative mood, lowercase, no trailing period, at most 72 characters; class names in backticks. An optional body after a blank line explains why. A public API change that breaks existing code gets `!` and a `BREAKING CHANGE: …` footer (nuget.org package – bump the major version).
- Example: ``fix(theming): repaint `ExDropDownButton` arrow in dark mode``.

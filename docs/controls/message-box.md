# ExMessageBox

`ExMessageBox` shows a message box in the colors of the application. The static `Show` methods take the same arguments as
`MessageBox.Show`, so replacing the class name is enough to give the message boxes of an application a dark theme.

# [System](#tab/system)

![ExMessageBox in the system look](../images/controls/message-box-system.png)

# [Light](#tab/light)

![ExMessageBox in a light theme](../images/controls/message-box-light.png)

# [Dark](#tab/dark)

![ExMessageBox in a dark theme](../images/controls/message-box-dark.png)

---

## Showing a message

```csharp
var result = ExMessageBox.Show(this, "Do you want to save the changes to Untitled.txt?", "ExControls",
    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
```

The overloads with a help file and `HelpNavigator` show a Help button like `MessageBox`. Every overload takes an optional
`countdown` in seconds, after which the message box closes itself. An instance gives more control:

```csharp
var message = new ExMessageBox(this, "The connection was lost.", "ExControls")
{
    Buttons = MessageBoxButtons.RetryCancel,
    Icon = MessageBoxIcon.Warning,
    Countdown = 30   // closes itself after 30 seconds
};
message.HelpRequested += (_, _) => OpenHelp();
var result = message.Show();
```

`Options`, `DefaultButton`, `ShowHelp` and `Form` (the `ExMessageBoxForm` of the message) are available on the instance
as well.

## Style

`ExMessageBox.Style` is shared by all message boxes. Set it when the theme of the application changes:

```csharp
ExMessageBox.Style = theme.Look == ExLook.System ? new ExMessageBoxStyle() : new ExMessageBoxStyle
{
    Look = theme.Look,
    UseDarkTitleBar = isDark,
    BackColor = theme.BoxBackColor,
    ForeColor = theme.BoxForeColor,
    FooterBackColor = theme.PanelBackColor,
    ButtonBackColor = theme.ButtonBackColor,
    ButtonForeColor = theme.ButtonForeColor,
    ButtonBorderColor = theme.BorderColor,
    AccentColor = theme.AccentColor
};
```

`Look` draws the buttons like [ExButton](button.md) in the Windows 10 or Windows 11 look, `AccentColor` colors the
default button and the hover and pressed states. `ButtonMouseOverColor`, `ButtonMouseDownColor` and
`ButtonFocusBorderColor` override these states, `LabelFont` and `ButtonsFont` change the fonts and `ButtonBorderSize`
the border of the buttons in the Windows 10 look. A property left `null` keeps the default. While a Windows contrast
theme is on, the message box uses only the fonts of the style.

## Texts and icons

The texts of the buttons are static properties (`ButtonOKText`, `ButtonCancelText`, `ButtonYesText`, `ButtonNoText`,
`ButtonAbortText`, `ButtonRetryText`, `ButtonIgnoreText`, `ButtonHelpText`). By default they come from the resources of
Windows in its display language, like the buttons of `MessageBox`.

The icons are the stock icons of Windows. `ExMessageBox.IconProvider` replaces them, for example by icons of the
application that fit a dark theme:

```csharp
ExMessageBox.IconProvider = (icon, control) => icon switch
{
    MessageBoxIcon.Error => Icons.Error32,
    MessageBoxIcon.Warning => Icons.Warning32,
    _ => null   // the stock icon
};
```

The message box doesn't dispose the image, the application owns it.

## API

- <xref:ExControls.ExMessageBox>, <xref:ExControls.ExMessageBoxStyle>, <xref:ExControls.ExMessageBoxForm>

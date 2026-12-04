# ExDateTimePicker

`ExDateTimePicker` is a date and time picker drawn completely by the library, without the Win32 `DateTimePicker`. Its
public API mirrors `DateTimePicker`, so the two controls are interchangeable, and its drop-down is an
[ExCalendar](calendar.md).

# [System](#tab/system)

![ExDateTimePicker in the system look](../images/controls/date-time-picker-system.png)

# [Light](#tab/light)

![ExDateTimePicker in a light theme](../images/controls/date-time-picker-light.png)

# [Dark](#tab/dark)

![ExDateTimePicker in a dark theme](../images/controls/date-time-picker-dark.png)

---

## Same API as DateTimePicker

`Value`, `MinDate`, `MaxDate`, `Format`, `CustomFormat`, `ShowUpDown`, `ShowCheckBox`, `Checked`, `DropDownAlign`,
`Text` and the events `ValueChanged`, `CheckedChanged`, `FormatChanged`, `DropDown` and `CloseUp` work as in
`DateTimePicker`. `MinimumDateTime` and `MaximumDateTime` are the limits of the control. `ShowDropDown()` and
`CloseDropDown()` open and close the calendar from code.

`Calendar` is the `ExCalendar` of the drop-down: set its `ShowWeekNumbers`, `TodayText` or colors there.

## Colors

In the Windows 10 and Windows 11 looks the control draws its frame like an editable [ExComboBox](combo-box.md), rounded
in Windows 11, with the drop-down or spin buttons inside it. The border with focus and the hover and pressed states of
the buttons come from `AccentColor`. In the system look the control draws itself in the system colors.

| Property | Description |
| --- | --- |
| `Look` | `System` (default) leaves the drawing to Windows, `Windows10` and `Windows11` draw the control like that Windows version. |
| `AccentColor` | Border with focus, buttons under the mouse and while pressed. |
| `BorderColor` | Border of the control. |
| `ButtonBackColor`, `ArrowColor` | Drop-down or spin button. |
| `SelectedFieldBackColor`, `SelectedFieldForeColor` | Selected field (day, month…) being edited. |
| `DisabledBackColor`, `DisabledForeColor` | A disabled control, or an unchecked one with `ShowCheckBox`. |

`HighlightColor` has no effect in the Windows looks.

## Theme

| Theme color | Used for |
| --- | --- |
| `BoxBackColor`, `BoxForeColor` | Background, text, button and arrow. |
| `BorderColor` | Border, text of a disabled or unchecked control. |
| `AccentColor` | Border with focus, buttons under the mouse and while pressed. |
| `HighlightBackColor`, `HighlightForeColor` | Selected field. |

The theme is applied to the drop-down calendar too.

## API

- <xref:ExControls.ExDateTimePicker>

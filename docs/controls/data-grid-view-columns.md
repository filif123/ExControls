# DataGridView columns

`DataGridViewExCheckBoxColumn` and `DataGridViewExComboBoxColumn` are `DataGridView` columns whose cells draw like
[ExCheckBox](check-box.md) and [ExComboBox](combo-box.md) in the Windows 10 and Windows 11 looks.

# [System](#tab/system)

![DataGridView with Ex columns in the system look](../images/controls/data-grid-view-system.png)

# [Light](#tab/light)

![DataGridView with Ex columns in a light theme](../images/controls/data-grid-view-light.png)

# [Dark](#tab/dark)

![DataGridView with Ex columns in a dark theme](../images/controls/data-grid-view-dark.png)

---

## Columns

Both columns derive from the WinForms columns (`DataGridViewCheckBoxColumn`, `DataGridViewComboBoxColumn`), so data
binding, `Items`, `DataSource` and `ThreeState` work as usual. The properties of the column are copied to its cell
template and to the cells of the existing rows.

| Column | Properties |
| --- | --- |
| `DataGridViewExCheckBoxColumn` | `Look`, `AccentColor`, `AccentForeColor`, `BorderColor`, `MarkColor`, `SquareBackColor` |
| `DataGridViewExComboBoxColumn` | `Look`, `StyleNormal`, `StyleHighlight`, `StyleSelected`, `StyleDisabled`, `DropDownBackColor`, `DropDownSelectedBackColor` |

The combo box cells are edited in a `DataGridViewExComboBoxEditingControl`, an `ExComboBox` with the styles of the
column.

## Theme

The columns implement `IThemeable`, but `DataGridViewColumn` isn't a control, so `ExThemer` doesn't reach them. The
handler of the grid applies the theme to them:

```csharp
ExThemer.Register<DataGridView>((grid, theme) =>
{
    foreach (var column in grid.Columns.OfType<IThemeable>())
        column.ApplyTheme(theme);
    // ... colors of the grid, its headers and cells
});
```

| Theme color | Check box column | Combo box column |
| --- | --- | --- |
| `AccentColor`, `AccentForeColor` | Checked box and its mark. | |
| `BorderColor` | Border of the box. | Border of the field. |
| `MarkColor` | Check mark. | |
| `PanelBackColor` | Background of the box. | |
| `BoxBackColor` | | Background of the drop-down list. |
| `ButtonBackColor`, `ButtonForeColor` | | Field and its button. |
| `HighlightBackColor` | | Border under the mouse and in edit, selected row of the list. |

The rest of the grid (background, headers, cell styles) is styled by the handler itself, see the example in
[Themes](../articles/themes.md#handlers-for-standard-controls).

## API

- <xref:ExControls.DataGridViewExCheckBoxColumn>, <xref:ExControls.DataGridViewExCheckBoxCell>
- <xref:ExControls.DataGridViewExComboBoxColumn>, <xref:ExControls.DataGridViewExComboBoxCell>,
  <xref:ExControls.DataGridViewExComboBoxEditingControl>


// ReSharper disable UnusedMember.Global

namespace ExControls;

/// <summary>
/// Control that shows the selected color; a click opens a color dialog (<see cref="ExColorSelector.Dialog" />) to change it.
/// </summary>
[Designer("ExControls.Designers.ExColorSelectorDesigner, ExControls")]
[DefaultProperty(nameof(SelectedColor))]
[DefaultEvent(nameof(SelectedColorChanged))]
#if NETFRAMEWORK
[ToolboxBitmap(typeof(ColorDialog), "ColorDialog.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExColorSelector.ico")]
#endif
public partial class ExColorSelector : UserControl, IThemeable
{
    private Color _selectedColor;
    private Color _borderColor;
    private int _borderWidth;
    private BorderStyle _borderStyle;

    /// <summary>Occurs when the <see cref="SelectedColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the SelectedColor property changes.")]
    public event EventHandler? SelectedColorChanged;

    /// <summary>
    /// Sets the panel colors by the theme (also in the system style) and in the custom style the border to
    /// <see cref="ExTheme.BorderColor" />.
    /// </summary>
    /// <param name="theme">theme to apply</param>
    public void ApplyTheme(ExTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        ExThemer.KeepDefaults(this, theme, nameof(BorderColor));
        BackColor = theme.PanelBackColor;
        ForeColor = theme.PanelForeColor;
        if (theme.Look != ExLook.System)
            BorderColor = theme.BorderColor;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExColorSelector" /> class.
    /// </summary>
    public ExColorSelector()
    {
        InitializeComponent();
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        _borderWidth = 1;
        _borderColor = Color.Black;
        _selectedColor = Color.Transparent;
        _borderStyle = BorderStyle.FixedSingle;
        Invalidate();
    }

    /// <summary>
    /// Gets or sets selected color.
    /// </summary>
    [ExDescription("Gets or sets selected color.", true)]
    [DefaultValue(typeof(Color), "Transparent")]
    public Color SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (_selectedColor == value)
                return;
            _selectedColor = value;
            OnSelectedColorChanged();
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets color of border of this Control.
    /// </summary>
    [ExDescription("Gets or sets width of border of this Control.", true)]
    [DefaultValue(typeof(Color), "Black")]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (_borderColor == value)
                return;
            _borderColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets width of border of this Control.
    /// </summary>
    [ExDescription("Gets or sets width of border of this Control.", true)]
    [DefaultValue(1)]
    public int BorderWidth
    {
        get => _borderWidth;
        set
        {
            if (_borderWidth == value)
                return;
            _borderWidth = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets style of border of this Control.
    /// </summary>
    [ExDescription("Gets or sets style of border of this Control.", true)]
    [DefaultValue(BorderStyle.FixedSingle)]
    public new BorderStyle BorderStyle
    {
        get => _borderStyle;
        set
        {
            if (_borderStyle == value)
                return;
            _borderStyle = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Gets a dialog associated with this control.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [ExDescription("Gets a dialog associated with this control.", true)]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public ColorDialog Dialog => colorDialog;

    private void ExColorSelector_Click(object sender, EventArgs e)
    {
        colorDialog.Color = SelectedColor;
        var result = colorDialog.ShowDialog();
        if (result == DialogResult.OK) 
            SelectedColor = colorDialog.Color;
    }

    private void ExColorSelector_Paint(object sender, PaintEventArgs e)
    {
        if (_selectedColor != Color.Empty && _selectedColor != Color.Transparent)
            e.Graphics.Clear(_selectedColor);

        if (BorderStyle == BorderStyle.None)
            return;

        using var pen = new Pen(BorderColor, BorderWidth);
        var rec = e.ClipRectangle;
        if (BorderStyle == BorderStyle.Fixed3D) 
            e.Graphics.DrawRectangle(pen, rec);
        else
        {
            rec.Height -= BorderWidth;
            rec.Width -= BorderWidth;
            //BUG From BorderWidth = 3 it does not work
            rec.X = BorderWidth - 1;
            rec.Y = BorderWidth - 1;
            e.Graphics.DrawRectangle(pen, rec);
        }
    }

    /// <summary>Raises the <see cref="SelectedColorChanged" /> event.</summary>
    protected virtual void OnSelectedColorChanged()
    {
        SelectedColorChanged?.Invoke(this, EventArgs.Empty);
    }
}
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace ExControls;

/// <summary>
/// Border of an <see cref="ExButton" /> and colors that override its hover, pressed and focus states in the Windows 10 and
/// Windows 11 looks; an empty color keeps the state derived from <see cref="ExButton.AccentColor" />. In the system look
/// they apply only with <see cref="FlatStyle.Flat" />.
/// </summary>
[TypeConverter(typeof(ExpandableObjectConverter))]
public class ExFlatButtonAppearance
{
    private readonly ButtonBase _owner;
    private Color _mouseDownBorderColor = Color.Empty;
    private Color _mouseOverBorderColor = Color.Empty;
    private Color _focusBorderColor = Color.Empty;
    // vlastne hodnoty - tlacidlu WinForms sa prenesu len vo vzhlade, ktory ich pouziva (ExButton.SyncFlatAppearance)
    private int _borderSize = 1;
    private Color _mouseDownBackColor = Color.Empty;
    private Color _mouseOverBackColor = Color.Empty;

    private Color _borderColor = Color.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExFlatButtonAppearance" /> class.
    /// </summary>
    /// <param name="owner">The button whose appearance is configured.</param>
    public ExFlatButtonAppearance(ButtonBase owner) => this._owner = owner;

    /// <summary>
    /// Gets or sets the width of the button border in pixels in the Windows 10 look; 0 = no border. The Windows 11 look
    /// always has a 1 px rounded border.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonBorderSizeDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(1)]
    public int BorderSize
    {
        get => _borderSize;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), value, "The border size must not be negative.");
            if (_borderSize == value)
                return;
            _borderSize = value;
            Sync();
        }
    }

    /// <summary>
    /// Gets or sets the border color of the button; <see cref="Color.Empty" /> = a shade between the background and the
    /// text.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonBorderColorDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(typeof(Color), "")]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (_borderColor == value)
                return;
            _borderColor = value;
            Sync();
            _owner.Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the background color of the button when it is checked.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonCheckedBackColorDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(typeof(Color), "")]
    public Color CheckedBackColor
    {
        get => _owner.FlatAppearance.CheckedBackColor;
        set => _owner.FlatAppearance.CheckedBackColor = value;
    }

    /// <summary>
    /// Gets or sets the background color of the button while the mouse button is pressed over it;
    /// <see cref="Color.Empty" /> = the background tinted with the accent color.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonMouseDownBackColorDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(typeof(Color), "")]
    public Color MouseDownBackColor
    {
        get => _mouseDownBackColor;
        set
        {
            if (_mouseDownBackColor == value)
                return;
            _mouseDownBackColor = value;
            Sync();
        }
    }

    /// <summary>
    /// Gets or sets the background color of the button when the mouse pointer is over it; <see cref="Color.Empty" /> = the
    /// background lightly tinted with the accent color.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonMouseOverBackColorDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(typeof(Color), "")]
    public Color MouseOverBackColor
    {
        get => _mouseOverBackColor;
        set
        {
            if (_mouseOverBackColor == value)
                return;
            _mouseOverBackColor = value;
            Sync();
        }
    }

    /// <summary>
    /// Gets or sets the border color of the button while the mouse button is pressed over it;
    /// <see cref="Color.Empty" /> = a darker accent color.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonMouseDownBackColorDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(typeof(Color), "")]
    public Color MouseDownBorderColor
    {
        get => _mouseDownBorderColor;
        set
        {
            if (_mouseDownBorderColor == value)
                return;
            _mouseDownBorderColor = value;
            _owner.Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the border color of the button when the mouse pointer is over it; <see cref="Color.Empty" /> = the
    /// accent color.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonMouseOverBackColorDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(typeof(Color), "")]
    public Color MouseOverBorderColor
    {
        get => _mouseOverBorderColor;
        set
        {
            if (_mouseOverBorderColor == value)
                return;
            _mouseOverBorderColor = value;
            _owner.Invalidate();
        }
    }

    /// <summary>
    /// Gets or sets the border color of the button when it has focus (and is not the default button);
    /// <see cref="Color.Empty" /> keeps the border color unchanged.
    /// </summary>
    [Browsable(true)]
    [NotifyParentProperty(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("ButtonMouseOverBackColorDescr")]
    [EditorBrowsable(EditorBrowsableState.Always)]
    [DefaultValue(typeof(Color), "")]
    public Color FocusBorderColor
    {
        get => _focusBorderColor;
        set
        {
            if (_focusBorderColor == value)
                return;
            _focusBorderColor = value;
            _owner.Invalidate();
        }
    }

    // ExButton prenesie hodnoty podla vzhladu, ine tlacidlo ich dostane priamo
    private void Sync()
    {
        if (_owner is ExButton button)
        {
            button.SyncFlatAppearance();
            return;
        }

        _owner.FlatAppearance.BorderSize = _borderSize;
        _owner.FlatAppearance.BorderColor = _borderColor;
        _owner.FlatAppearance.MouseDownBackColor = _mouseDownBackColor;
        _owner.FlatAppearance.MouseOverBackColor = _mouseOverBackColor;
    }

    /// <summary>Returns a string that represents the current object.</summary>
    /// <returns>A string that represents the current object.</returns>
    public override string ToString() => "";
}

using ExControls.Controls;
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable UnusedMember.Global

namespace ExControls;

/// <summary>
/// Extended CheckedListBox control: in the custom style it draws the items with its own box, check mark, highlight and focus
/// colors.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(CheckedListBox), "CheckedListBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExCheckedListBox.ico")]
#endif
public class ExCheckedListBox : CheckedListBox, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.KeepDefaults(this, theme, nameof(BackColor), nameof(ForeColor), nameof(BorderColor), nameof(SquareBackColor),
            nameof(MarkColor), nameof(BorderStyle), nameof(FocusedBackColor), nameof(HighlightColor), nameof(AccentColor), nameof(AccentForeColor));
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        if (theme.Look != ExLook.System)
        {
            BackColor = theme.BoxBackColor;
            ForeColor = theme.BoxForeColor;
            BorderColor = theme.BorderColor;
            SquareBackColor = theme.BoxBackColor;
            MarkColor = theme.MarkColor;
            // okraj ako ExTextBox, zoznam bez okraja v navrhu ostava bez okraja
            if (BorderStyle != BorderStyle.None)
                BorderStyle = BorderStyle.FixedSingle;
            FocusedBackColor = theme.BorderColor;
            HighlightColor = theme.HighlightBackColor;
            AccentColor = theme.AccentColor;
            AccentForeColor = theme.AccentForeColor;
        }

        this.SetBorderColor(theme.Look != ExLook.System && BorderStyle != BorderStyle.None ? theme.BorderColor : null);
        this.SetDarkScrollBars(theme.DarkScrollBars);
    }

    private Color _borderColor;

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _disabledForeColor;
    private Color _focusedBackColor;
    private Color _highlightColor;
    private int _hoverIndex = -1;
    private Color _markColor;
    private Color _squareBackColor;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExCheckedListBox" /> class in the default style.
    /// </summary>
    public ExCheckedListBox()
    {
        _borderColor = Color.Black;
        _markColor = Color.Black;
        _squareBackColor = Color.White;
        _highlightColor = SystemColors.Highlight;
        _disabledForeColor = Color.DimGray;
        _focusedBackColor = Color.Gray;

        Invalidate();
    }

    /// <summary>
    /// Color of the CheckBox's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Color of the CheckBox's border.")]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Color of the CheckBox's mark
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Color of the CheckBox's mark.")]
    public Color MarkColor
    {
        get => _markColor;
        set
        {
            _markColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Background color of CheckBox's square
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Background color of CheckBox's square.")]
    public Color SquareBackColor
    {
        get => _squareBackColor;
        set
        {
            _squareBackColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Color of the border and mark of CheckBox when mouse is over the Control
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Highlight")]
    [ExDescription("Color of the border and mark of CheckBox when mouse is over the Control.")]
    public Color HighlightColor
    {
        get => _highlightColor;
        set
        {
            _highlightColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Foreground color of text if Control is disabled
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "DimGray")]
    [ExDescription("Foreground color of text if Control is disabled.")]
    public Color DisabledForeColor
    {
        get => _disabledForeColor;
        set
        {
            _disabledForeColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Background color of focused row in ListBox
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Gray")]
    [ExDescription("Background color of focused row in ListBox.")]
    public Color FocusedBackColor
    {
        get => _focusedBackColor;
        set
        {
            _focusedBackColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Fill of a checked box in the Windows 11 look, border and mark under the mouse in the Windows 10 look (<see cref="Look" />).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 103, 192")]
    [ExDescription("Fill of a checked box in the Windows 11 look, border and mark under the mouse in the Windows 10 look.")]
    public Color AccentColor
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
            Invalidate();
        }
    } = ExColors.Windows11Accent;

    /// <summary>
    /// Mark on the <see cref="AccentColor" /> fill in the Windows 11 look (<see cref="Look" />).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "White")]
    [ExDescription("Mark on the accent fill in the Windows 11 look.")]
    public Color AccentForeColor
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
            Invalidate();
        }
    } = Color.White;

    /// <inheritdoc />
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(ExLook.System)]
    [ExDescription("Look of the control: Windows draws it (System) or it draws itself like a Windows 10 or Windows 11 control.")]
    public ExLook Look
    {
        get => _look;
        set
        {
            if (_look == value)
                return;
            var wasSystem = IsSystemLook;
            _look = value;
            if (wasSystem != IsSystemLook)
            {
                DrawMode = IsSystemLook ? DrawMode.Normal : DrawMode.OwnerDrawFixed;
            }

            Invalidate();
            OnLookChanged();
        }
    }

    /// <summary>Occurs when the <see cref="Look" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the Look property changes.")]
    public event EventHandler? LookChanged;

    /// <summary>Raises the <see cref="LookChanged" /> event.</summary>
    protected virtual void OnLookChanged() => LookChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>
    /// Gets or sets whether Windows draws the control. Obsolete: use <see cref="Look" />; <see langword="false" /> keeps
    /// a custom look or sets the look of the running Windows version.
    /// </summary>
    [Obsolete(ExLookCompat.DefaultStyleMessage)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool DefaultStyle
    {
        get => IsSystemLook;
        set => Look = ExLookCompat.FromDefaultStyle(value, Look);
    }

    /// <summary>Occurs when the <see cref="Look" /> property changes. Obsolete: use <see cref="LookChanged" />.</summary>
    [Obsolete(ExLookCompat.DefaultStyleChangedMessage)]
    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public event EventHandler? DefaultStyleChanged
    {
        add => LookChanged += value;
        remove => LookChanged -= value;
    }

    /// <inheritdoc />
    protected override void OnCreateControl()
    {
        base.OnCreateControl();

        if (!IsSystemLook)
            SetStyle(ControlStyles.ResizeRedraw, true);
        else
            SetStyle(ControlStyles.ResizeRedraw, true);
    }

    /// <inheritdoc />
    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnDrawItem(e);
            return;
        }

        var r = e.Bounds;
        r.Height += 1;

        var focus = (e.State & DrawItemState.Focus) == DrawItemState.Focus;
        using var bc = new SolidBrush(focus ? FocusedBackColor : BackColor);
        e.Graphics.FillRectangle(bc, r);

        var renderer = ExRenderer.For(Look);
        var size = renderer.GetCheckBoxSize(DeviceDpi / 96f);
        // stvorcek zvisle v strede polozky
        var box = new Rectangle(r.X + 1, e.Bounds.Y + (e.Bounds.Height - size.Height) / 2, size.Width, size.Height);
        TextRenderer.DrawText(e.Graphics, Items[e.Index].ToString(), Font, new Point(box.Right + 2, r.Y), Enabled ? ForeColor : DisabledForeColor);

        var state = _hoverIndex == e.Index ? ExControlState.Hot : Enabled ? ExControlState.Normal : ExControlState.Disabled;
        renderer.DrawCheckBox(e.Graphics, box, GetItemCheckState(e.Index), state,
            new CheckColors(BorderColor, SquareBackColor, MarkColor, HighlightColor, DisabledForeColor, AccentColor, AccentForeColor));
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        // udalost MouseMove aj vo vlastnom style (napr. napoveda polozky v okne)
        base.OnMouseMove(e);
        if (IsSystemLook)
            return;

        var index = IndexFromPoint(e.Location);
        SetHoverIndex(index >= 0 && GetItemRectangle(index).Contains(e.Location) ? index : -1);
    }

    // zvyraznenie polozky pod mysou: prekresli sa len predtym a teraz zvyraznena polozka - prekreslenie celeho zoznamu
    // (najma viacstlpcoveho) pri kazdom prechode na inu polozku blikalo
    private void SetHoverIndex(int index)
    {
        if (_hoverIndex == index)
            return;
        var previous = _hoverIndex;
        _hoverIndex = index;
        InvalidateItem(previous);
        InvalidateItem(index);
    }

    private void InvalidateItem(int index)
    {
        if (index >= 0 && index < Items.Count)
            Invalidate(GetItemRectangle(index));
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (!IsSystemLook)
            SetHoverIndex(-1);
    }
}
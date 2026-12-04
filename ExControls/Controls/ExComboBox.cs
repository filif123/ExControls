using System.Runtime.InteropServices;
using ExControls.Controls;
// ReSharper disable UnusedMember.Global
// ReSharper disable EventNeverSubscribedTo.Global
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable VirtualMemberNeverOverridden.Global

namespace ExControls;

/// <summary>
/// Extended ComboBox control: in the custom style it draws itself with separate colors for the normal, hover, selected and
/// disabled states (<see cref="ExComboBoxStyle" />) and can use dark scroll bars.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(ComboBox), "ComboBox.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExComboBox.ico")]
#endif
public class ExComboBox : ComboBox, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        // prvok s vlastnym vzhladom z navrhu ho ponecha aj pri systemovom vzhlade temy
        ExThemer.KeepDefaults(this, theme, nameof(Look), nameof(BackColor), nameof(ForeColor),
            nameof(DropDownSelectedRowBackColor), nameof(DropDownSelectedRowForeColor), nameof(DropDownBackColor), nameof(AccentColor));
        // BackColor a ForeColor prvku sa zapisuju aj do StyleNormal - obnovia sa az po nich
        ExThemer.KeepDefaults(StyleNormal, theme, nameof(ExComboBoxStyle.BackColor), nameof(ExComboBoxStyle.ForeColor),
            nameof(ExComboBoxStyle.BorderColor), nameof(ExComboBoxStyle.ArrowColor), nameof(ExComboBoxStyle.ButtonBackColor),
            nameof(ExComboBoxStyle.ButtonBorderColor));
        ExThemer.KeepDefaults(StyleDisabled, theme, nameof(ExComboBoxStyle.BackColor), nameof(ExComboBoxStyle.ForeColor));
        Look = ExThemer.ResolveLook(Look, theme);
        UseDarkScrollBar = theme.DarkScrollBars;
        if (IsSystemLook)
            return;

        BackColor = theme.BoxBackColor;
        ForeColor = theme.BoxForeColor;
        DropDownSelectedRowBackColor = theme.HighlightBackColor;
        DropDownSelectedRowForeColor = theme.HighlightForeColor;
        DropDownBackColor = theme.BoxBackColor;
        AccentColor = theme.AccentColor;
        StyleNormal.BorderColor = theme.BorderColor;
        StyleNormal.ArrowColor = theme.BoxForeColor;
        // combo box na vyber je vo vzhladoch tlacidlo so sipkou
        StyleNormal.ButtonBackColor = theme.ButtonBackColor;
        StyleNormal.ButtonBorderColor = theme.BoxBackColor;
        StyleDisabled.BackColor = theme.BoxBackColor;
        // zakazany text vybledne k pozadiu pola (farba okraja by na ploche tlacidla v tmavej teme zmizla)
        StyleDisabled.ForeColor = ExThemer.DisabledTextColor(theme.BoxForeColor, theme.BoxBackColor);
    }

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private bool _drawing;
    private Color _dropDownBackColor;
    private Color _dropDownSelectedRowBackColor;
    private Color _dropDownSelectedRowForeColor;

    private bool _hover;
    private bool _selected;

    private SolidBrush _listbrush;
    private ComboBoxEdit? _editControl;
    private Font? _fieldHeightFont;
    private int _fieldHeight;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExComboBox" /> class in the default style.
    /// </summary>
    public ExComboBox()
    {
        SuspendLayout();

        StyleNormal = new ExComboBoxStyle(StyleType.Normal);
        StyleHighlight = new ExComboBoxStyle(StyleType.Hover);
        StyleSelected = new ExComboBoxStyle(StyleType.Selected);
        StyleDisabled = new ExComboBoxStyle(StyleType.Disabled);

        StyleNormal.PropertyChanged += StyleOnPropertyChanged;
        StyleDisabled.PropertyChanged += StyleOnPropertyChanged;
        StyleHighlight.PropertyChanged += StyleOnPropertyChanged;
        StyleSelected.PropertyChanged += StyleOnPropertyChanged;

        _dropDownSelectedRowBackColor = SystemColors.Highlight;
        _dropDownSelectedRowForeColor = SystemColors.HighlightText;
        _dropDownBackColor = Color.White;

        base.DoubleBuffered = true;
        _listbrush = new SolidBrush(DropDownBackColor);
        ResumeLayout();
        Invalidate();
    }

    /// <summary>
    /// Don't use directly in the code.
    /// </summary>
    [Browsable(false)]
    public Color ActualBackColor { get; private set; }

    /// <summary>
    /// Don't use directly in code.
    /// </summary>
    [Browsable(false)]
    public Color ActualForeColor { get; private set; }

    /// <summary>
    /// Normal style of the Control (when is inactive).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("Normal style of the Control (when is inactive).")]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [DisplayName("StyleNormal")]
    [DefaultValue(null)]
    public ExComboBoxStyle StyleNormal { get; set; }

    /// <summary>
    /// Highlight style of the Control (when mouse is over control). Not used by the Windows 10 and Windows 11 looks
    /// (<see cref="Look" />): the hover state comes from <see cref="AccentColor" />.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("Highlight style of the Control (when mouse is over control).")]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [DisplayName("StyleHighlight")]
    [DefaultValue(null)]
    public ExComboBoxStyle StyleHighlight { get; set; }

    /// <summary>
    /// Selected style of the Control (when control is selected). Not used by the Windows 10 and Windows 11 looks
    /// (<see cref="Look" />): the focus state comes from <see cref="AccentColor" />.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("Selected style of the Control (when control is selected).")]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [DisplayName("StyleSelected")]
    [DefaultValue(null)]
    public ExComboBoxStyle StyleSelected { get; set; }

    /// <summary>
    /// Disabled style of the Control (when control is not Enabled).
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [ExDescription("Disabled style of the Control (when control is not Enabled).")]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [DisplayName("StyleDisabled")]
    [DefaultValue(null)]
    public ExComboBoxStyle StyleDisabled { get; set; }

    /// <summary>
    /// Border of the combo box under the mouse and with focus in the Windows 10 and Windows 11 looks (<see cref="Look" />);
    /// the background under the mouse is tinted with it.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 103, 192")]
    [ExDescription("Border under the mouse and with focus in the Windows 10 and Windows 11 looks.")]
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
    /// Color of the selected row in drop down menu
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Highlight")]
    [ExDescription("Color of the selected row in drop down menu.")]
    public Color DropDownSelectedRowBackColor
    {
        get => _dropDownSelectedRowBackColor;
        set
        {
            if (_dropDownSelectedRowBackColor == value)
                return;
            _dropDownSelectedRowBackColor = value;
            Invalidate();
            OnDropDownSelectedRowBackColorChanged();
        }
    }

    /// <summary>
    /// Text color of the selected row in drop down menu
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "HighlightText")]
    [ExDescription("Text color of the selected row in drop down menu.")]
    public Color DropDownSelectedRowForeColor
    {
        get => _dropDownSelectedRowForeColor;
        set
        {
            if (_dropDownSelectedRowForeColor == value)
                return;
            _dropDownSelectedRowForeColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Background color of the drop down menu.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "White")]
    [ExDescription("Background color of the drop down menu.")]
    public Color DropDownBackColor
    {
        get => _dropDownBackColor;
        set
        {
            if (_dropDownBackColor == value)
                return;
            _dropDownBackColor = value;
            Invalidate();
            OnDropDownBackColorChanged();
        }
    }

    /// <summary>
    /// Draw mode of ComboBox
    /// </summary>
    [DefaultValue(DrawMode.Normal)]
    public new DrawMode DrawMode
    {
        get => base.DrawMode;
        set
        {
            if (value != DrawMode.Normal) Look = ExLookCompat.FromDefaultStyle(false, Look);

            base.DrawMode = value;
        }
    }

    /// <inheritdoc />
    [Browsable(false)]
    public override Color BackColor
    {
        get => base.BackColor;
        set
        {
            StyleNormal.BackColor = value;
            base.BackColor = value;
        }
    }

    /// <inheritdoc />
    [Browsable(false)]
    public override Color ForeColor
    {
        get => base.ForeColor;
        set
        {
            StyleNormal.ForeColor = value;
            base.ForeColor = value;
        }
    }

    // pri vypnuti sa editovatelny zoznam prepne na DropDownList (tmavy vzhlad), pri zapnuti sa vrati
    private bool _dropDownBeforeDisable;

    /// <summary>
    /// Gets or sets a value indicating whether the control can respond to user interaction.
    /// </summary>
    [DefaultValue(true)]
    public new bool Enabled
    {
        get => base.Enabled;
        set
        {
            switch (value)
            {
                case false when !IsSystemLook && DropDownStyle == ComboBoxStyle.DropDown:
                    _dropDownBeforeDisable = true;
                    DropDownStyle = ComboBoxStyle.DropDownList;
                    break;
                case true when !IsSystemLook && _dropDownBeforeDisable:
                    _dropDownBeforeDisable = false;
                    DropDownStyle = ComboBoxStyle.DropDown;
                    break;
            }

            base.Enabled = value;
        }
    }

    /// <summary>
    /// Gets or sets whether the drop-down list uses dark (DarkMode_Explorer) scroll bars.
    /// </summary>
    [DefaultValue(false)]
    public bool UseDarkScrollBar { get; set; }

    // rozbalovaci zoznam ma tmave posuvniky
    private bool _darkDropDownList;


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

    /// <summary>Occurs when the <see cref="DropDownSelectedRowBackColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the DropDownSelectedRowBackColor property changes.")]
    public event EventHandler? DropDownSelectedRowBackColorChanged;

    /// <summary>Occurs when the <see cref="DropDownBackColor" /> property changes.</summary>
    [ExCategory("Changed Property")]
    [ExDescription("Occurs when the DropDownBackColor property changes.")]
    public event EventHandler? DropDownBackColorChanged;

    private void StyleOnPropertyChanged(object? sender, ExPropertyChangedEventArgs e)
    {
        if (!_drawing) Invalidate();
    }

    /// <summary>Raises the <see cref="System.Windows.Forms.Control.HandleCreated" /> event.</summary>
    /// <param name="e">An <see cref="System.EventArgs" /> that contains the event data.</param>
    protected override void OnHandleCreated(EventArgs e)
    {
        this.SetTheme(IsSystemLook ? WindowsTheme.Default : WindowsTheme.None);
        var info = GetComboboxInfo();
        _editControl = new ComboBoxEdit(this);
        _editControl.AssignHandle(info.hwndEdit);
        base.OnHandleCreated(e);
    }

    /// <summary>Raises the <see cref="System.Windows.Forms.Control.HandleDestroyed" /> event.</summary>
    /// <param name="e">An <see cref="System.EventArgs" /> that contains the event data.</param>
    protected override void OnHandleDestroyed(EventArgs e)
    {
        _listbrush.Dispose();
        _editControl?.ReleaseHandle();
        base.OnHandleDestroyed(e);
    }

    /// <summary>Raises the <see cref="System.Windows.Forms.ComboBox.SelectedIndexChanged" /> event.</summary>
    /// <param name="e">An <see cref="System.EventArgs" /> that contains the event data. </param>
    protected override void OnSelectedIndexChanged(EventArgs e)
    {
        base.OnSelectedIndexChanged(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void WndProc(ref Message m)
    {
        if (!IsSystemLook)
        {
            switch (m.GetMsg())
            {
                case Win32.WM.PAINT:
                {
                    var hdc = Win32.BeginPaint(m.HWnd, out var ps);
                    try
                    {
                        using var buffer = BufferedGraphicsManager.Current.Allocate(hdc, ClientRectangle);
                        OnPaint(new PaintEventArgs(buffer.Graphics, ClientRectangle));
                        buffer.Render(hdc);
                    }
                    finally
                    {
                        Win32.EndPaint(m.HWnd, ref ps);
                    }

                    m.Result = IntPtr.Zero;
                    return;
                }
                case Win32.WM.ERASEBKGND:
                    m.Result = (IntPtr)1;
                    return;
                case Win32.WM.CB_SETITEMHEIGHT when m.WParam == (IntPtr)(-1):
                    // vyska pola (ItemHeight po zmene pisma) - pole ostane vysoke ako vo Windows
                    m.LParam = (IntPtr)FieldHeight();
                    break;
            }
        }

        base.WndProc(ref m);

        if (IsSystemLook)
            return;

        switch (m.GetMsg())
        {
            case Win32.WM.REFLECT_MEASUREITEM:
            {
                // vlastne kreslenie: WinForms da poli ItemHeight (FontHeight + 2), Windows by malo pole podla pisma
                var item = Marshal.PtrToStructure<Win32.MEASUREITEMSTRUCT>(m.LParam);
                if (item.itemID == uint.MaxValue)
                {
                    item.itemHeight = (uint)FieldHeight();
                    Marshal.StructureToPtr(item, m.LParam, false);
                }

                break;
            }
            case Win32.WM.CTLCOLORLISTBOX:
            {
                _listbrush.Dispose();
                _listbrush = new SolidBrush(DropDownBackColor);
                m.Result = _listbrush.GetHbrush();
                break;
            }
        }
    }

    // vyska pola ako vo Windows: combo bez vlastneho kreslenia ma pole o 2 vyssie nez text pisma (GDI)
    private int FieldHeight()
    {
        var font = Font;
        if (Equals(font, _fieldHeightFont))
            return _fieldHeight;

        using var g = Graphics.FromHwnd(IntPtr.Zero);
        var hdc = g.GetHdc();
        var hfont = font.ToHfont();
        try
        {
            var previous = Win32.SelectObject(hdc, hfont);
            _ = Win32.GetTextMetrics(hdc, out var metrics);
            Win32.SelectObject(hdc, previous);
            _fieldHeight = metrics.tmHeight + 2;
        }
        finally
        {
            Win32.DeleteObject(hfont);
            g.ReleaseHdc(hdc);
        }

        _fieldHeightFont = font;
        return _fieldHeight;
    }

    private Win32.COMBOBOXINFO GetComboboxInfo()
    {
        var info = new Win32.COMBOBOXINFO { cbSize = Marshal.SizeOf<Win32.COMBOBOXINFO>() };
        _ = Win32.GetComboBoxInfo(Handle, ref info);
        return info;
    }

    /// <inheritdoc />
    protected override void OnDropDown(EventArgs e)
    {
        // Install wrapper
        base.OnDropDown(e);

        // zoznam si temu pamata - predvolena sa mu vrati len po tmavej
        if (UseDarkScrollBar == _darkDropDownList)
            return;

        // Retrieve handle to dropdown list
        var info = GetComboboxInfo();
        ExTools.SetTheme(info.hwndList, UseDarkScrollBar ? WindowsTheme.DarkExplorer : WindowsTheme.Default);
        _darkDropDownList = UseDarkScrollBar;
    }

    // farby zakazaneho pola - bez farby v StyleDisabled ako pozadie rodica a siva
    internal Color DisabledBackColor => StyleDisabled.BackColor ?? Parent?.BackColor ?? BackColor;

    internal Color DisabledForeColor => StyleDisabled.ForeColor ?? SystemColors.GrayText;

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnPaint(e);
            return;
        }

        _drawing = true;

        var g = e.Graphics;

        var size = TextRenderer.MeasureText(g, Text, Font);
        var textStart = new Point(2, (int)Math.Round(ClientRectangle.Height / 2d - size.Height / 2d));
        var dropButton = new Rectangle(Width - 20, 0, 20, Height);

        // nenastavene farby stylov sa dopocitaju len na kreslenie - do stylov sa nezapisuju, inak by po zmene temy
        // ostali farby z predchadzajucej
        var back = StyleNormal.BackColor ?? Color.White;
        var fore = StyleNormal.ForeColor ?? Color.Black;
        var border = StyleNormal.BorderColor ?? Color.DimGray;
        var arrow = StyleNormal.ArrowColor ?? Color.Black;
        var backbut = StyleNormal.ButtonBackColor ?? back;
        var borbut = StyleNormal.ButtonBorderColor ?? back;
        var bbfirst = StyleNormal.ButtonRenderFirst ?? true;

        if (!Enabled)
        {
            back = DisabledBackColor;
            fore = DisabledForeColor;
            if (StyleDisabled.BorderColor.HasValue) border = StyleDisabled.BorderColor.Value;
            arrow = StyleDisabled.ArrowColor ?? SystemColors.GrayText;
            backbut = StyleDisabled.ButtonBackColor ?? StyleNormal.ButtonBackColor ?? back;
            borbut = StyleDisabled.ButtonBorderColor ?? back;
            if (StyleDisabled.ButtonRenderFirst.HasValue) bbfirst = StyleDisabled.ButtonRenderFirst.Value;
        }

        ActualBackColor = back;
        ActualForeColor = fore;

        if (ActualBackColor != base.BackColor) base.BackColor = ActualBackColor;
        if (ActualForeColor != base.ForeColor) base.ForeColor = ActualForeColor;

        var state = !Enabled ? ExControlState.Disabled
            : (_hover ? ExControlState.Hot : ExControlState.Normal) | (_selected ? ExControlState.Focused : ExControlState.Normal)
              | (DroppedDown ? ExControlState.Pressed : ExControlState.Normal);
        ExRenderer.For(Look).DrawComboBox(g, new Rectangle(0, 0, Width, Height), dropButton, state, DropDownStyle != ComboBoxStyle.DropDownList,
            new ComboColors(back, border, arrow, backbut, borbut, bbfirst, AccentColor, Parent?.BackColor ?? back));

        if (DropDownStyle == ComboBoxStyle.DropDownList)
        {
            // dlhy text sa nesmie kreslit cez tlacidlo so sipkou - skrati sa s tromi bodkami
            var textBounds = new Rectangle(textStart.X, textStart.Y, Math.Max(0, dropButton.Left - textStart.X - 2), Height - textStart.Y);
            // pozadie pod mysou je ine ako back - text bez vlastneho pozadia
            TextRenderer.DrawText(g, Text, Font, textBounds, fore, Color.Empty,
                (RightToLeft == RightToLeft.Yes ? TextFormatFlags.Right : TextFormatFlags.Default) |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        base.OnPaint(e);

        _drawing = false;
    }

    /// <inheritdoc />
    protected override void OnCreateControl()
    {
        base.OnCreateControl();

        if (!IsSystemLook)
        {
            SetStyle(ControlStyles.DoubleBuffer, true);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Opaque, true);
        }
    }


    /// <inheritdoc />
    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnDrawItem(e);
            return;
        }

        if ((e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit)
        {
            // Editacnu cast (DropDownList) kresli nativny ComboBox mimo WM_PAINT priamo na obrazovku
            // (napr. pri zmene fokusu) - namiesto toho ju nechame prekreslit v OnPaint.
            Invalidate();
            return;
        }

        if (e.Index >= 0)
        {
            var selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var bBrush = new SolidBrush(selected ? DropDownSelectedRowBackColor : DropDownBackColor))
                e.Graphics.FillRectangle(bBrush, e.Bounds);
            // vybrany riadok ma text farbou zvyraznenia (vo svetlej teme biely na modrom), ostatne farbou pola
            var fore = selected ? DropDownSelectedRowForeColor : StyleNormal.ForeColor ?? e.ForeColor;
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), e.Font, e.Bounds.Location, fore);
        }
        else
        {
            using var back = new SolidBrush(DropDownBackColor);
            e.Graphics.FillRectangle(back, e.Bounds);
        }

        e.DrawFocusRectangle();

        base.OnDrawItem(e);
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnMouseEnter(e);
            return;
        }

        if (!_hover)
        {
            _hover = true;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnMouseLeave(e);
            return;
        }

        if (_hover && !_selected)
        {
            _hover = false;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnGotFocus(e);
            return;
        }

        if (!_selected)
        {
            _hover = true;
            _selected = true;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnLostFocus(e);
            return;
        }

        if (_selected)
        {
            _hover = false;
            _selected = false;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnEnter(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnEnter(e);
            return;
        }

        if (!_selected)
        {
            _hover = true;
            _selected = true;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnLeave(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnLeave(e);
            return;
        }

        if (_selected)
        {
            _hover = false;
            _selected = false;
            Invalidate();
        }
    }

    /// <summary>Raises the <see cref="DropDownSelectedRowBackColorChanged" /> event.</summary>
    protected virtual void OnDropDownSelectedRowBackColorChanged()
    {
        DropDownSelectedRowBackColorChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Raises the <see cref="DropDownBackColorChanged" /> event.</summary>
    protected virtual void OnDropDownBackColorChanged()
    {
        DropDownBackColorChanged?.Invoke(this, EventArgs.Empty);
    }

    private sealed class ComboBoxEdit : NativeWindow
    {
        private readonly ExComboBox _parent;

        public ComboBoxEdit(ExComboBox parent)
        {
            _parent = parent;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (_parent.IsSystemLook || m.Msg != (int) Win32.WM.PAINT) 
                return;
            if (_parent.Enabled || _parent.DropDownStyle != ComboBoxStyle.DropDown) 
                return;

            var g = Graphics.FromHwnd(Handle);
            var backColor = _parent.DisabledBackColor;
            var foreColor = _parent.DisabledForeColor;
            Win32.GetWindowRect(new HandleRef(this, Handle), out var rec);
            var recc = new Rectangle(0, 0, rec.Width, rec.Height);
            g.Clear(backColor);
            TextRenderer.DrawText(g, _parent.Text, _parent.Font, recc, foreColor, backColor, ExTextBox.ConvertAligment(HorizontalAlignment.Left));
            m.Result = IntPtr.Zero;
        }
    }
}

using ExControls.Controls;
// ReSharper disable ClassWithVirtualMembersNeverInherited.Global
// ReSharper disable UnusedMember.Global

namespace ExControls;

/// <summary>
/// Extended NumericUpDown control: in the custom style it draws the border and the up-down buttons itself with its own colors.
/// </summary>
#if NETFRAMEWORK
[ToolboxBitmap(typeof(NumericUpDown), "NumericUpDown.bmp")]
#else
[ToolboxBitmap(typeof(ToolboxIcons), "Toolbox.ExNumericUpDown.ico")]
#endif
public class ExNumericUpDown : NumericUpDown, IExControl, IThemeable
{
    /// <inheritdoc />
    public void ApplyTheme(ExTheme theme)
    {
        ExThemer.KeepDefaults(this, theme, nameof(BorderStyle), nameof(BackColor), nameof(ForeColor), nameof(ArrowsColor), nameof(BorderColor),
            nameof(AccentColor));
        ExThemer.KeepDefaults(this, theme, nameof(Look));
        Look = ExThemer.ResolveLook(Look, theme);
        if (theme.Look == ExLook.System)
            return;

        BackColor = theme.BoxBackColor;
        ForeColor = theme.BoxForeColor;
        ArrowsColor = theme.ButtonForeColor;
        BorderColor = theme.BorderColor;
        AccentColor = theme.AccentColor;
    }

    private readonly UpDownButtons _newButtonUpDown;
    private readonly Control _originalButtonUpDown;
    private Color _arrowsColor;
    private Color _borderColor;

    private ExLook _look;

    private bool IsSystemLook => _look == ExLook.System;
    private Color _highlightColor;
    private bool _hover;
    private bool _selected;
    private Color _selectedButtonColor;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExNumericUpDown" /> class in the default style.
    /// </summary>
    public ExNumericUpDown()
    {
        _originalButtonUpDown = Controls[0];
        _newButtonUpDown = new UpDownButtons(this);
        var textBox = Controls[1];
        textBox.MouseEnter += TextBox_MouseEnter;
        textBox.MouseLeave += TextBox_MouseLeave;

        var defaultButtonsWidth = LogicalToDeviceUnits(16);
        _newButtonUpDown.TabStop = false;
        _newButtonUpDown.Size = new Size(defaultButtonsWidth, PreferredHeight);
        _newButtonUpDown.UpDown += OnUpDown;

        _borderColor = Color.Gainsboro;
        _arrowsColor = Color.Black;
        _highlightColor = SystemColors.Highlight;
        _selectedButtonColor = SystemColors.Highlight;

        base.DoubleBuffered = true;

        Invalidate(true);
    }

    /// <summary>
    /// Color of the Control's border when mouse is over the Control. Not used by the Windows 10 and Windows 11 looks
    /// (<see cref="Look" />): the border does not change, like in Windows.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Highlight")]
    [ExDescription("Color of the Control's border when mouse is over the Control.")]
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
    /// Color of the arrows which is in this Control on the Up and Down buttons
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Black")]
    [ExDescription("Color of the arrows which is in this Control in the Up and Down buttons.")]
    public Color ArrowsColor
    {
        get => _arrowsColor;
        set
        {
            _arrowsColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Color of the Control's border
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "Gainsboro")]
    [ExDescription("Color of the Control's border.")]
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
    /// Color the Up and Down buttons when they are selected. Not used by the Windows 10 and Windows 11 looks
    /// (<see cref="Look" />): the pressed button is drawn like in Windows.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(SystemColors), "Highlight")]
    [ExDescription("Color the Up and Down buttons when they are selected.")]
    public Color SelectedButtonColor
    {
        get => _selectedButtonColor;
        set
        {
            _selectedButtonColor = value;
            Invalidate();
        }
    }

    /// <summary>
    /// Border of the Up and Down buttons under the mouse in the Windows 10 and Windows 11 looks (<see cref="Look" />); the
    /// background under the mouse is tinted with it.
    /// </summary>
    [Browsable(true)]
    [ExCategory(CategoryType.Appearance)]
    [DefaultValue(typeof(Color), "0, 103, 192")]
    [ExDescription("Border of the Up and Down buttons under the mouse in the Windows 10 and Windows 11 looks.")]
    public Color AccentColor
    {
        get;
        set
        {
            if (field == value)
                return;
            field = value;
            Invalidate(true);
        }
    } = ExColors.Windows11Accent;

    /// <summary>Gets or sets the background color for the text box portion of the spin box (also known as an up-down control).</summary>
    /// <returns>A <see cref="System.Drawing.Color" /> that represents the background color of the text box portion of the spin box.</returns>
    public override Color BackColor
    {
        get => base.BackColor;
        set
        {
            if (base.BackColor == value)
                return;

            base.BackColor = value;
            _newButtonUpDown.BackColor = value;
            Invalidate(true);
        }
    }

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
                if (IsSystemLook)
                {
                    Controls.Remove(_newButtonUpDown);
                    Controls.Add(_originalButtonUpDown);
                }
                else
                {
                    Controls.Remove(_originalButtonUpDown);
                    Controls.Add(_newButtonUpDown);
                    BorderStyle = BorderStyle.FixedSingle;
                }
            }

            PerformLayout();

            Invalidate(true);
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

    private void TextBox_MouseEnter(object? sender, EventArgs e) => UpdateHover();

    private void TextBox_MouseLeave(object? sender, EventArgs e) => UpdateHover();

    /// <summary>
    /// Sets the hover state by the actual cursor position over the whole control (the text box and the buttons are separate
    /// windows, so Enter/Leave of the individual parts do not tell whether the cursor really left the control) and repaints
    /// the children too - the buttons draw the highlighted outline by _hover.
    /// </summary>
    private void UpdateHover()
    {
        if (IsSystemLook)
            return;

        var hover = _selected || (IsHandleCreated && ClientRectangle.Contains(PointToClient(MousePosition)));
        if (_hover == hover)
            return;

        _hover = hover;
        Invalidate(true);
    }

    private void OnUpDown(object? source, UpDownEventArgs e)
    {
        if (e.ButtonID == 1)
        {
            UpButton();
        }
        else
        {
            if (e.ButtonID != 2)
                return;
            DownButton();
        }
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (IsSystemLook)
            return;

        DrawInternal(e.Graphics);
    }

    // ram sa pod mysou ani s fokusom nemeni (ako NumericUpDown vo Windows), zakazany je svetlejsi
    private void DrawInternal(Graphics g)
    {
        g.Clear(BackColor);
        DrawFrame(g, ClientRectangle);
    }

    // ram pola (vo vzhlade Windows 11 zaobleny); tlacidla ho kreslia tiez - posunuty do svojich suradnic
    private void DrawFrame(Graphics g, Rectangle bounds) =>
        ExRenderer.For(Look).DrawFieldFrame(g, bounds, Parent?.BackColor ?? BackColor,
            Enabled ? BorderColor : ExColors.Blend(BorderColor, BackColor, 0.5), DeviceDpi / 96f);

    /// <inheritdoc />
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);

        // vola sa uz z konstruktora NumericUpDown, pred vytvorenim tlacidiel
        if (_newButtonUpDown is null || _originalButtonUpDown is null)
            return;

        // tlacidla na mieste povodnych (sirka podla DPI, strana podla UpDownAlign) vo vnutri ramu ako vo Windows s temou -
        // bez temy by povodne siahali cez ram, ukotvene vpravo by ram prekryli
        var border = BorderStyle == BorderStyle.None ? 0 : 1;
        var inner = Rectangle.Inflate(ClientRectangle, -border, -border);
        var original = _originalButtonUpDown.Bounds;
        _newButtonUpDown.Bounds = Rectangle.FromLTRB(Math.Max(original.Left, inner.Left), inner.Top,
            Math.Min(original.Right, inner.Right), inner.Bottom);
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnMouseEnter(e);
            return;
        }

        UpdateHover();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        if (IsSystemLook)
        {
            base.OnMouseLeave(e);
            return;
        }

        UpdateHover();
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
            Invalidate(true);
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
            _selected = false;
            _hover = IsHandleCreated && ClientRectangle.Contains(PointToClient(MousePosition));
            Invalidate(true);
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
            Invalidate(true);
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
            _selected = false;
            _hover = IsHandleCreated && ClientRectangle.Contains(PointToClient(MousePosition));
            Invalidate(true);
        }
    }

    private sealed class UpDownButtons : Control
    {
        private readonly ExNumericUpDown _parent;
        private ButtonId _captured;
        private bool _doubleClickFired;
        private ButtonId _mouseOver;
        private ButtonId _pushed;
        private System.Windows.Forms.Timer? _timer;
        private int _timerInterval;
        private UpDownEventHandler? _upDownEventHandler;

        internal UpDownButtons(ExNumericUpDown parent)
        {
            SetStyle(ControlStyles.FixedHeight, true);
            SetStyle(ControlStyles.FixedWidth, true);
            SetStyle(ControlStyles.Selectable, false);
            DoubleBuffered = true;
            _parent = parent;
        }

        public event UpDownEventHandler UpDown
        {
            add => _upDownEventHandler += value;
            remove => _upDownEventHandler -= value;
        }

        private void BeginButtonPress(MouseEventArgs e)
        {
            var num = Size.Height / 2;
            if (e.Y < num)
            {
                _pushed = _captured = ButtonId.Up;
                Invalidate();
            }
            else
            {
                _pushed = _captured = ButtonId.Down;
                Invalidate();
            }

            Capture = true;
            OnUpDown(new UpDownEventArgs((int)_pushed));
            StartTimer();
        }

        private void EndButtonPress()
        {
            _pushed = ButtonId.None;
            _captured = ButtonId.None;
            StopTimer();
            Capture = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            if (e.Button == MouseButtons.Left)
                BeginButtonPress(e);
            if (e.Clicks == 2 && e.Button == MouseButtons.Left)
                _doubleClickFired = true;
            _parent.OnMouseDown(TranslateMouseEvent(this, e));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (Capture)
            {
                var clientRectangle = ClientRectangle;
                clientRectangle.Height /= 2;
                if (_captured == ButtonId.Down)
                    clientRectangle.Y += clientRectangle.Height;
                if (clientRectangle.Contains(e.X, e.Y))
                {
                    if (_pushed != _captured)
                    {
                        StartTimer();
                        _pushed = _captured;
                        Invalidate();
                    }
                }
                else if (_pushed != ButtonId.None)
                {
                    StopTimer();
                    _pushed = ButtonId.None;
                    Invalidate();
                }
            }

            // Pri rychlom pohybe moze WM_MOUSELEAVE (postnuta sprava) predbehnut este nespracovany WM_MOUSEMOVE
            // so suradnicami vnutri tlacidla - preto sa zvyraznenie urcuje podla skutocnej polohy kurzora.
            UpdateMouseOver();
            _parent.UpdateHover();

            _parent.OnMouseMove(TranslateMouseEvent(this, e));
        }

        private ButtonId HitTest(Point pt)
        {
            var clientRectangle1 = ClientRectangle;
            var clientRectangle2 = ClientRectangle;
            clientRectangle1.Height /= 2;
            clientRectangle2.Y += clientRectangle2.Height / 2;
            if (clientRectangle1.Contains(pt))
                return ButtonId.Up;
            return clientRectangle2.Contains(pt) ? ButtonId.Down : ButtonId.None;
        }

        /// <summary>
        /// Sets the highlighted button by the current cursor position (not by the coordinates from the message).
        /// </summary>
        private void UpdateMouseOver()
        {
            var over = IsHandleCreated ? HitTest(PointToClient(MousePosition)) : ButtonId.None;
            if (_mouseOver == over)
                return;
            _mouseOver = over;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            UpdateMouseOver();
            _parent.UpdateHover();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                EndButtonPress();
                // Po uvolneni capture uz kurzor nemusi byt nad tlacidlom.
                UpdateMouseOver();
            }

            var screen = PointToScreen(new Point(e.X, e.Y));
            var e1 = TranslateMouseEvent(this, e);

            if (e.Button == MouseButtons.Left)
            {
                if (Win32.WindowFromPoint(new Win32.POINT(screen.X, screen.Y)) == Handle)
                {
                    if (!_doubleClickFired)
                    {
                        _parent.OnClick(e1);
                    }
                    else
                    {
                        _doubleClickFired = false;
                        _parent.OnDoubleClick(e1);
                        _parent.OnMouseDoubleClick(e1);
                    }
                }

                _doubleClickFired = false;
            }

            _parent.OnMouseUp(e1);
        }

        private MouseEventArgs TranslateMouseEvent(IWin32Window child, MouseEventArgs e)
        {
            if (child == null || !IsHandleCreated || !_parent.IsHandleCreated)
                return e;
            var pt = new Win32.POINT(e.X, e.Y);
            _ = Win32.MapWindowPoints(child.Handle, _parent.Handle, ref pt, 1);
            return new MouseEventArgs(e.Button, e.Clicks, pt.X, pt.Y, e.Delta);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Poistka: ak kurzor uz nie je nad tlacidlom, nekreslit ho zvyraznene.
            if (_mouseOver != ButtonId.None && !ClientRectangle.Contains(PointToClient(MousePosition)))
                _mouseOver = ButtonId.None;

            DrawInternal(e.Graphics);
        }

        private void DrawInternal(Graphics g)
        {
            g.Clear(_parent.BackColor);

            var renderer = ExRenderer.For(_parent.Look);
            var colors = new ButtonColors(_parent.BackColor, _parent.BorderColor, _parent.AccentColor, _parent.BackColor);
            var scale = DeviceDpi / 96f;
            var (up, down) = renderer.SplitSpin(ClientRectangle);
            renderer.DrawSpinButton(g, up, true, StateOf(ButtonId.Up), colors, _parent.ArrowsColor, scale);
            renderer.DrawSpinButton(g, down, false, StateOf(ButtonId.Down), colors, _parent.ArrowsColor, scale);
            // zaoblene rohy ramu pola zasahuju do tlacidiel
            _parent.DrawFrame(g, new Rectangle(-Left, -Top, _parent.Width, _parent.Height));
        }

        private ExControlState StateOf(ButtonId button)
        {
            if (!_parent.Enabled)
                return ExControlState.Disabled;

            var state = _mouseOver == button ? ExControlState.Hot : ExControlState.Normal;
            return _pushed == button ? state | ExControlState.Pressed : state;
        }

        private void OnUpDown(UpDownEventArgs upevent)
        {
            _upDownEventHandler?.Invoke(this, upevent);
        }

        private void StartTimer()
        {
            if (_timer == null)
            {
                _timer = new System.Windows.Forms.Timer();
                _timer.Tick += TimerHandler;
            }

            _timerInterval = 500;
            _timer.Interval = _timerInterval;
            _timer.Start();
        }

        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }
        }

        private void TimerHandler(object? source, EventArgs args)
        {
            if (!Capture)
            {
                EndButtonPress();
            }
            else
            {
                OnUpDown(new UpDownEventArgs((int)_pushed));
                if (_timer == null)
                    return;
                _timerInterval *= 7;
                _timerInterval /= 10;
                if (_timerInterval < 1)
                    _timerInterval = 1;
                _timer.Interval = _timerInterval;
            }
        }
    }

    private enum ButtonId
    {
        None,
        Up,
        Down
    }
}
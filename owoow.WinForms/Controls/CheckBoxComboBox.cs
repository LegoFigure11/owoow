using System.ComponentModel;
using System.Data;

namespace owoow.WinForms.Controls;

public partial class CheckBoxComboBox : ComboBox, IMessageFilter
{
    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_LBUTTONDBLCLK = 0x0203;
    private const int WM_RBUTTONDOWN = 0x0204;
    private const int WM_MBUTTONDOWN = 0x0207;
    private const int WM_NCLBUTTONDOWN = 0x00A1;
    private const int WM_NCRBUTTONDOWN = 0x00A4;

    private readonly CheckedListBox _clb;
    private readonly FocusAwareToolStripDropDown _drop;
    private readonly ToolStripControlHost _host;
    private readonly ToolStripControlHost _headerHost;
    private readonly ToolStrip _headerStrip;
    private readonly ToolStripButton _presetsButton;
    private readonly FocusAwareContextMenuStrip _presetsMenu;

    private Form? _ownerForm;
    private DateTime _lastClosedTime = DateTime.MinValue;

    public event ItemCheckEventHandler? ItemCheckHandler;

    public CheckBoxComboBox()
    {
        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawFixed;

        _clb = new CheckedListBox
        {
            BorderStyle = BorderStyle.None,
            CheckOnClick = true
        };

        _clb.ItemCheck += (s, e) =>
        {
            ItemCheckHandler?.Invoke(this, e);
            BeginInvoke(new Action(UpdateDisplayText));
        };

        _host = new(_clb)
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            AutoSize = false
        };

        _drop = new()
        {
            Padding = Padding.Empty,
            BackColor = SystemColors.ControlLight
        };

        _clb.KeyDown += (s, e) =>
        {
            if (e.Alt && (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up))
            {
                _drop.Close();
                Focus();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                SetAllItemsChecked(true);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.D)
            {
                SetAllItemsChecked(false);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        };

        _headerStrip = new()
        {
            GripStyle = ToolStripGripStyle.Hidden,
            BackColor = SystemColors.ControlLight,
            Dock = DockStyle.Top,
            AutoSize = false,
        };

        ToolStripButton selectAllBtn = new("All")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            ForeColor = SystemColors.HotTrack
        };
        selectAllBtn.Click += (s, e) => SetAllItemsChecked(true);

        ToolStripButton clearBtn = new("None")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            ForeColor = SystemColors.HotTrack
        };
        clearBtn.Click += (s, e) => SetAllItemsChecked(false);

        var presetSeparator = new ToolStripSeparator { Visible = false };

        _presetsMenu = new(_drop);

        _presetsButton = new("More ▾")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            ForeColor = SystemColors.HotTrack,
            Visible = false
        };

        _presetsButton.Click += (s, e) =>
        {
            if (_presetsMenu.Visible)
            {
                _presetsMenu.Close();
                return;
            }

            var btnBounds = _presetsButton.Bounds;
            var screenPt = _headerStrip.PointToScreen(new Point(btnBounds.Left, btnBounds.Bottom));
            _presetsMenu.Show(screenPt);
        };

        _presetsMenu.Closed += (s, e) =>
        {
            if (_drop.Visible)
            {
                BeginInvoke(new Action(() =>
                {
                    if (_drop.Visible)
                        _clb.Focus();
                }));
            }
        };

        _drop.Closing += (s, e) =>
        {
            if (e.CloseReason is ToolStripDropDownCloseReason.AppClicked or ToolStripDropDownCloseReason.AppFocusChange)
            {
                var cursor = Cursor.Position;
                if (_drop.Bounds.Contains(cursor) || (_presetsMenu.Visible && _presetsMenu.Bounds.Contains(cursor)))
                {
                    e.Cancel = true;
                }
            }
        };

        _headerStrip.ItemClicked += (s, e) =>
        {
            if (_drop.Visible && e.ClickedItem != _presetsButton)
            {
                _clb.Focus();
            }
        };

        _headerStrip.Items.Add(selectAllBtn);
        _headerStrip.Items.Add(new ToolStripSeparator());
        _headerStrip.Items.Add(clearBtn);

        _headerStrip.Items.Add(presetSeparator);
        _headerStrip.Items.Add(_presetsButton);

        _headerHost = new ToolStripControlHost(_headerStrip)
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            AutoSize = true
        };

        _drop.Items.Add(_headerHost);
        _drop.Items.Add(_host);

        _drop.Opened += (s, e) =>
        {
            Application.AddMessageFilter(this);
            AttachOwnerForm();
        };

        _drop.Closed += (s, e) =>
        {
            Application.RemoveMessageFilter(this);
            DetachOwnerForm();
            if (_presetsMenu.Visible)
                _presetsMenu.Close();
            _lastClosedTime = DateTime.Now;
        };
    }

    private void AttachOwnerForm()
    {
        DetachOwnerForm();
        _ownerForm = FindForm();
        _ownerForm?.Deactivate += OwnerForm_Deactivate;
    }

    private void DetachOwnerForm()
    {
        _ownerForm?.Deactivate -= OwnerForm_Deactivate;
        _ownerForm = null;
    }

    private void OwnerForm_Deactivate(object? sender, EventArgs e)
    {
        if (_drop.Visible && Form.ActiveForm != _ownerForm)
        {
            _drop.Close();
        }
    }

    [Category("Data")]
    [DefaultValue(null)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string[] CheckItems
    {
        get => [.. _clb.Items.Cast<string>()];
        set
        {
            _clb.BeginUpdate();
            try
            {
                _clb.Items.Clear();
                if (value is { Length: > 0 })
                    _clb.Items.AddRange(value);
            }
            finally
            {
                _clb.EndUpdate();
            }
        }
    }

    private bool ShouldSerializeCheckItems() => _clb.Items.Count > 0;

    public IEnumerable<object> CheckedItems => _clb.CheckedItems.Cast<object>();

    public void SetItemChecked(int index, bool checkedState)
    {
        _clb.SetItemChecked(index, checkedState);
        UpdateDisplayText();
    }

    public void SetAllItemsChecked(bool checkedState)
    {
        _clb.BeginUpdate();
        try
        {
            for (int i = 0; i < _clb.Items.Count; i++)
            {
                _clb.SetItemChecked(i, checkedState);
            }
        }
        finally
        {
            _clb.EndUpdate();
            UpdateDisplayText();
        }
    }

    public void AddPreset(string label, IEnumerable<object> itemsToSelect)
    {
        var targetSet = new HashSet<object>(itemsToSelect);

        var menuItem = new ToolStripMenuItem(label);
        menuItem.Click += (s, e) => SelectOnly(targetSet);

        _presetsMenu.Items.Add(menuItem);

        _presetsButton.Visible = true;
        int sepIndex = _headerStrip.Items.IndexOf(_presetsButton) - 1;
        if (sepIndex >= 0)
        {
            _headerStrip.Items[sepIndex].Visible = true;
        }
    }

    public void SelectOnly(IEnumerable<object> itemsToSelect)
    {
        var targetSet = itemsToSelect as HashSet<object> ?? [.. itemsToSelect];

        _clb.BeginUpdate();
        try
        {
            for (int i = 0; i < _clb.Items.Count; i++)
            {
                bool shouldCheck = targetSet.Contains(_clb.Items[i]);
                _clb.SetItemChecked(i, shouldCheck);
            }
        }
        finally
        {
            _clb.EndUpdate();
            UpdateDisplayText();
        }
    }

    public bool PreFilterMessage(ref Message m)
    {
        if (!_drop.Visible)
            return false;

        if (m.Msg is WM_LBUTTONDOWN or WM_RBUTTONDOWN or WM_MBUTTONDOWN
            or WM_NCLBUTTONDOWN or WM_NCRBUTTONDOWN)
        {
            var cursor = Cursor.Position;

            bool inDrop = _drop.Bounds.Contains(cursor);
            bool inMenu = _presetsMenu.Visible && _presetsMenu.Bounds.Contains(cursor);
            bool inCombo = RectangleToScreen(ClientRectangle).Contains(cursor);

            if (!inDrop && !inMenu && !inCombo)
            {
                _drop.Close();
            }
        }

        return false;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONDBLCLK)
        {
            Focus();
            if ((DateTime.Now - _lastClosedTime).TotalMilliseconds > 150)
            {
                ShowDropDown();
            }
            return;
        }

        base.WndProc(ref m);
    }

    private void ShowDropDown()
    {
        if (_drop.Visible)
        {
            _drop.Close();
            return;
        }

        var headerHeight = _headerStrip.GetPreferredSize(Size.Empty).Height;
        var headerSize = new Size(Width, headerHeight);
        _headerStrip.MinimumSize = headerSize;
        _headerStrip.Size = headerSize;
        _headerHost.Size = headerSize;

        var itemHeight = _clb.ItemHeight;
        var count = Math.Min(_clb.Items.Count, 8);
        var height = Math.Max(itemHeight + 4, count * itemHeight + 4);

        var size = new Size(Width, height);
        _clb.Size = size;
        _host.Size = size;

        _drop.Show(this, 0, Height);
        _clb.Focus();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Alt | Keys.Down) || keyData == (Keys.Alt | Keys.Up))
        {
            ShowDropDown();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        e.DrawBackground();
        var _checked = CheckedItems.ToList();
        var text = _checked.Count switch
        {
            0 => "Ignore",
            < 3 => string.Join(", ", _checked),
            _ when _checked.Count == _clb.Items.Count => $"All selected ({_checked.Count})",
            _ => $"{_checked.Count} selected"
        };
        var textColor = Enabled ? ForeColor : SystemColors.GrayText;

        TextRenderer.DrawText(
            e.Graphics,
            text,
            Font,
            e.Bounds,
            textColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    private void UpdateDisplayText() => Invalidate();
}

using System.ComponentModel;
using System.Data;

namespace owoow.WinForms.Controls;

public partial class CheckBoxComboBox : ComboBox
{
    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_LBUTTONDBLCLK = 0x0203;

    private readonly CheckedListBox _clb;
    private readonly ToolStripDropDown _drop;
    private readonly ToolStripControlHost _host;
    private readonly ToolStripControlHost _headerHost;
    private readonly ToolStrip _headerStrip;
    private readonly ToolStripDropDownButton _presetsButton;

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

        _host = new ToolStripControlHost(_clb)
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            AutoSize = false
        };

        _drop = new ToolStripDropDown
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

        _headerStrip = new ClickThroughToolStrip
        {
            GripStyle = ToolStripGripStyle.Hidden,
            BackColor = SystemColors.ControlLight,
            Dock = DockStyle.Top,
            AutoSize = false,
        };

        var selectAllBtn = new ToolStripButton("All")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            ForeColor = SystemColors.HotTrack
        };
        selectAllBtn.Click += (s, e) => SetAllItemsChecked(true);

        var clearBtn = new ToolStripButton("None")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            ForeColor = SystemColors.HotTrack
        };
        clearBtn.Click += (s, e) => SetAllItemsChecked(false);

        var presetSeparator = new ToolStripSeparator { Visible = false };

        _presetsButton = new ToolStripDropDownButton("More")
        {
            DisplayStyle = ToolStripItemDisplayStyle.Text,
            ForeColor = SystemColors.HotTrack,
            Visible = false
        };

        _presetsButton.DropDownOpening += (s, e) => _drop.AutoClose = false;
        _presetsButton.DropDownClosed += (s, e) =>
        {
            _drop.AutoClose = true;
            _drop.Focus();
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
        _drop.Closed += (s, e) => _lastClosedTime = DateTime.Now;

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

        _presetsButton.DropDownItems.Add(menuItem);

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

    protected override void WndProc(ref Message m)
    {
        // Intercept click before the native empty ComboBox popup can open and flash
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
        TextRenderer.DrawText(
            e.Graphics,
            text,
            Font,
            e.Bounds,
            ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }

    private void UpdateDisplayText() => Invalidate();
}

using owoow.WinForms.Controls;

namespace owoow.WinForms;

public static class WinFormsUtil
{
    internal static string GetText(this Control c) => c.InvokeRequired ? c.Invoke(() => c.Text) : c.Text;
    internal static void SetText(this Control c, string text) {
        if (c.InvokeRequired) c.Invoke(() => c.Text = text);
        else c.Text = text;
    }

    internal static uint GetValue(this NumericUpDown nud) =>
        (uint)(nud.InvokeRequired ? nud.Invoke(() => nud.Value) : nud.Value);

    internal static bool GetIsChecked(this CheckBox cb) => cb.InvokeRequired ? cb.Invoke(() => cb.Checked) : cb.Checked;

    internal static bool GetIsChecked(this RadioButton rb) => rb.InvokeRequired ? rb.Invoke(() => rb.Checked) : rb.Checked;

    internal static int GetSelectedIndex(this ComboBox cb) =>
        cb.InvokeRequired ? cb.Invoke(() => cb.SelectedIndex) : cb.SelectedIndex;

    internal static IEnumerable<object> GetCheckedItems(this CheckBoxComboBox cbcb) =>
        cbcb.InvokeRequired ? cbcb.Invoke(() => cbcb.CheckedItems) : cbcb.CheckedItems;

    internal static TabPage? GetSelectedTab(this TabControl tc) => tc.InvokeRequired ? tc.Invoke(() => tc.SelectedTab) : tc.SelectedTab;

    internal static DataGridViewColumn? GetColumnFromColumnName(this DataGridView dgv, string header) => dgv.InvokeRequired ? dgv.Invoke(() => dgv.Columns[header]) : dgv.Columns[header];

    extension(char c)
    {
        internal bool IsHex(bool allowHexPrefix = false) => char.IsBetween(c, '0', '9') || char.IsBetween(c, 'a', 'f') || char.IsBetween(c, 'A', 'F') || (allowHexPrefix && c is 'x' or 'X');
        internal bool IsDec(bool allowPeriod = false) => char.IsBetween(c, '0', '9') || (allowPeriod && c == '.');
        internal bool IsBin() => c is '0' or '1';
        internal bool IsBin0() => c is '0' or ',' or 'p' or 'P';
        internal bool IsBin1() => c is '1' or '.' or 's' or 'S';
    }
}

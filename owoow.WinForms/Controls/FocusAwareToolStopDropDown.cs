namespace owoow.WinForms.Controls;

public partial class FocusAwareToolStripDropDown : ToolStripDropDown
{
    private const int WM_ACTIVATEAPP = 0x001C;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_ACTIVATEAPP && m.WParam == IntPtr.Zero && Visible)
        {
            Close(ToolStripDropDownCloseReason.CloseCalled);
            return;
        }

        base.WndProc(ref m);
    }
}

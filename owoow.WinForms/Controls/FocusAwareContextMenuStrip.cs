namespace owoow.WinForms.Controls;

public partial class FocusAwareContextMenuStrip(ToolStripDropDown ownerDrop) : ContextMenuStrip
{
    private const int WM_ACTIVATEAPP = 0x001C;

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_ACTIVATEAPP && m.WParam == IntPtr.Zero)
        {
            if (Visible)
                Close(ToolStripDropDownCloseReason.CloseCalled);
            if (ownerDrop.Visible)
                ownerDrop.Close(ToolStripDropDownCloseReason.CloseCalled);
            return;
        }

        base.WndProc(ref m);
    }
}

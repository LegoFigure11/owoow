namespace owoow.WinForms.Controls;

public partial class ClickThroughToolStrip : ToolStrip
{
    private const int WM_MOUSEACTIVATE = 0x0021;
    private const int MA_ACTIVATE = 1;

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);

        if (m.Msg == WM_MOUSEACTIVATE && m.Result == 2) // MA_ACTIVATEANDEAT
        {
            m.Result = MA_ACTIVATE;
        }
    }
}

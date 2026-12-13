using owoow.Core.Enums;
using owoow.Core.Interfaces;
using owoow.Core.RNG.Generators.Item;
using System.Globalization;

namespace owoow.WinForms.Subforms;

public partial class TreeItem : Form
{
    readonly MainWindow MainWindow;
    readonly EncounterType Tab;
    List<TreeFrame> Frames = [];

    public TreeItem(MainWindow f, EncounterType tab)
    {
        InitializeComponent();
        MainWindow = f;
        Tab = tab;

        f.SetControlText(f.TB_Seed0.Text, TB_Seed0);
        f.SetControlText(f.TB_Seed1.Text, TB_Seed1);
        f.SetControlText(string.IsNullOrEmpty(f.TB_CurrentAdvances.Text) ? "0" : f.TB_CurrentAdvances.Text.Replace(",", string.Empty), TB_Tree_Initial);
        f.SetControlText(((TextBox)f.Controls.Find($"TB_{Tab}_NPCs", true).FirstOrDefault()!).Text, TB_Tree_NPCs);
        f.SetCheckBoxCheckedState(((CheckBox)f.Controls.Find($"CB_{Tab}_MenuClose", true).FirstOrDefault()!).Checked, CB_Tree_MenuClose);
        f.SetCheckBoxCheckedState(((CheckBox)f.Controls.Find($"CB_{Tab}_MenuClose_Direction", true).FirstOrDefault()!).Checked, CB_Tree_MenuClose_Direction);
        f.SetComboBoxSelectedIndex(0, CB_Item6, CB_Item7, CB_Item8, CB_Tree_Weather);
        f.SetComboBoxSelectedIndex(4, CB_Item1);
        f.SetComboBoxSelectedIndex(33, CB_Item2);
        f.SetComboBoxSelectedIndex(21, CB_Item3);
        f.SetComboBoxSelectedIndex(1, CB_Item4, CB_Item5);
        f.SetNUDValue(3, NUD_TableSize);

        TB_Seed0.KeyPress += f.KeyPress_AllowOnlyHex!;
        TB_Seed1.KeyPress += f.KeyPress_AllowOnlyHex!;
        TB_Seed0.KeyDown += f.State_HandlePaste!;
        TB_Seed1.KeyDown += f.State_HandlePaste!;

        TB_Tree_Initial.KeyPress += f.KeyPress_AllowOnlyNumerical!;
        TB_Tree_NPCs.KeyPress += f.KeyPress_AllowOnlyNumerical!;
        TB_Tree_Advances.KeyPress += f.KeyPress_AllowOnlyNumerical!;
        TB_Tree_Initial.KeyDown += f.Dec_HandlePaste!;
        TB_Tree_NPCs.KeyDown += f.Dec_HandlePaste!;
        TB_Tree_Advances.KeyDown += f.Dec_HandlePaste!;
    }

    private void B_Cramomatic_Search_Click(object sender, EventArgs e)
    {
        MainWindow.SetControlEnabledState(false, sender);

        if (string.IsNullOrEmpty(TB_Tree_Initial.Text)) TB_Tree_Initial.Text = "0";
        if (string.IsNullOrEmpty(TB_Tree_Advances.Text) || TB_Tree_Advances.Text is "0") TB_Tree_Advances.Text = "1";

        if (string.IsNullOrEmpty(TB_Seed0.Text)) TB_Seed0.Text = "0";
        if (string.IsNullOrEmpty(TB_Seed1.Text)) TB_Seed1.Text = "0";
        if (TB_Seed0.Text is "0" && TB_Seed1.Text is "0")
        {
            TB_Seed0.Text = "1337";
            TB_Seed1.Text = "1390";
        }

        TB_Seed0.Text = TB_Seed0.Text.PadLeft(16, '0');
        TB_Seed1.Text = TB_Seed1.Text.PadLeft(16, '0');

        var initial = ulong.Parse(TB_Tree_Initial.Text);
        var advances = ulong.Parse(TB_Tree_Advances.Text);

        var s0 = ulong.Parse(TB_Seed0.Text, NumberStyles.AllowHexSpecifier);
        var s1 = ulong.Parse(TB_Seed1.Text, NumberStyles.AllowHexSpecifier);

        Core.RNG.GeneratorConfig config = new()
        {
            ConsiderMenuClose = CB_Tree_MenuClose.Checked,
            MenuCloseIsHoldingDirection = CB_Tree_MenuClose_Direction.Checked,
            MenuCloseNPCs = uint.Parse(TB_Tree_NPCs.Text),
            Weather = Core.RNG.Util.GetWeatherType($"{CB_Tree_Weather.SelectedItem}"),

            FiltersEnabled = true,
        };
        var total = 0;
        for (var i = 0; i < 8; i++)
        {
            var active = NUD_TableSize.GetValue() > i;
            TreeItemEntry t = new()
            {
                Active = active,
                ItemName = Controls.Find($"CB_Item{i + 1}", true).FirstOrDefault()!.Text,
                RollNum = active ? (int)((NumericUpDown)(Controls.Find($"NUD_Weight{i + 1}", true).FirstOrDefault()!)).GetValue() : -1,
                Target = (int)((NumericUpDown)(Controls.Find($"NUD_Target{i + 1}", true).FirstOrDefault()!)).GetValue(),
            };
            config.TreeItems[i] = t;
            var col = DGV_Results.Columns[4 + i];
            col.Visible = t.Active;
            col.HeaderText = t.ItemName;

            if (t.RollNum != -1) total += t.RollNum;
        }

        if (total != 100)
        {
            this.DisplayMessageBox($"Total of activated rows in \"Chance\" column must equal 100! Current total: {total}");
            MainWindow.SetControlEnabledState(true, sender);
            return;
        }

        Task.Run(async () =>
        {
            Frames = await Task.Run(async () => await Tree.Generate(s0, s1, initial, initial + advances, config).ConfigureAwait(false));

            MainWindow.SetBindingSourceDataSource(Frames, TreeResultsSource);

            MainWindow.SetControlEnabledState(true, sender);
        });
    }

    private void TreeItem_FormClosing(object sender, FormClosingEventArgs e)
    {
        MainWindow.TreeItemFormOpen = false;
        MainWindow.SetCheckBoxCheckedState(CB_Tree_MenuClose_Direction.Checked, (CheckBox)MainWindow.Controls.Find($"CB_{Tab}_MenuClose_Direction", true).FirstOrDefault()!);
        MainWindow.SetControlText(TB_Tree_NPCs.Text, (TextBox)MainWindow.Controls.Find($"TB_{Tab}_NPCs", true).FirstOrDefault()!);
    }

    private void CB_Tree_MenuClose_CheckedChanged(object sender, EventArgs e)
    {
        var c = CB_Tree_MenuClose.Checked;
        MainWindow.SetControlEnabledState(c, CB_Tree_MenuClose_Direction, L_Tree_NPCs, TB_Tree_NPCs);
        MainWindow.SetMenuClose(c);
    }

    private void CB_Leave(object sender, EventArgs e)
    {
        var cb = (ComboBox)sender;
        var last = cb.SelectedIndex;
        var text = cb.Text;
        var items = cb.Items.Cast<string>().ToList();
        var match = items.Find(e => e.Equals(text, StringComparison.CurrentCultureIgnoreCase));
        cb.SelectedIndex = match is not null ? items.IndexOf(match) : Math.Max(last, 0);
    }

    public void SetSeeds(string s0, string s1)
    {
        MainWindow.SetControlText(s0, TB_Seed0);
        MainWindow.SetControlText(s1, TB_Seed1);
        Focus();
    }

    public void SetMenuClose(bool check)
    {
        MainWindow.SetCheckBoxCheckedState(check, CB_Tree_MenuClose);
    }

    public void SetMenuCloseDirection(bool check)
    {
        MainWindow.SetCheckBoxCheckedState(check, CB_Tree_MenuClose_Direction);
    }

    private void CB_Tree_MenuClose_Direction_CheckedChanged(object sender, EventArgs e)
    {
        MainWindow.SetMenuCloseDirection(CB_Tree_MenuClose_Direction.Checked);
    }

    private void NUD_TableSize_ValueChanged(object sender, EventArgs e)
    {
        var val = (int)NUD_TableSize.GetValue();
        for (var i = 1; i <= 8; i++)
        {
            var en = i <= val;
            Controls.Find($"CB_Item{i}", true).FirstOrDefault()!.Enabled = en;
            Controls.Find($"NUD_Weight{i}", true).FirstOrDefault()!.Enabled = en;
            Controls.Find($"NUD_Target{i}", true).FirstOrDefault()!.Enabled = en;
        }
    }
}

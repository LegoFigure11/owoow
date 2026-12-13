using owoow.Core.Interfaces;
using owoow.Core.RNG.Generators.Misc;
using PKHeX.Core;
using static owoow.Core.RNG.Validators.Validator;

namespace owoow.Core.RNG.Generators.Item;

public static class Tree
{
    public static Task<List<TreeFrame>> Generate(ulong s0, ulong s1, ulong start, ulong end, GeneratorConfig config)
    {
        // Derived from https://github.com/Lusamine/SysBot.NET/blob/moarencounterbots/SysBot.Pokemon/SWSH/BotEncounter/EncounterBotTreeRNGSWSH.cs#L73-L90
        // Thanks Anubis!

        return Task.Run(() =>
        {
            List<TreeFrame> frames = [];

            uint Jump = 0;

            (s0, s1) = Util.XoroshiroJump(s0, s1, start);
            Xoroshiro128Plus outer = new(s0, s1);

            List<int> table = [];
            foreach (var item in config.TreeItems)
            {
                table.Add(item.RollNum);
            }

            for (ulong i = start; i <= end; i++)
            {
                var os = outer.GetState();
                var rng = new Xoroshiro128Plus(os.s0, os.s1);
                outer.Next();

                if (config.ConsiderMenuClose)
                {
                    Jump = MenuClose.GetAdvances(ref rng, config.MenuCloseNPCs, config.MenuCloseIsHoldingDirection, config.Weather);
                }

                var health = 100 - (int)rng.NextInt(59) - 21;
                int[] items = [0, 0, 0, 0, 0, 0, 0, 0];

                var shakes = 0;
                while (health > 0)
                {
                    var shake = (int)rng.NextInt(7) + 8;
                    health -= shake;
                    if (health <= 0) break;

                    shakes++;
                    var num = (int)rng.NextInt(3) + 1;
                    for (var j = 0; j < num; j++)
                    {
                        var idx = (int)rng.NextInt(100);
                        var item = GetItemFromIndex(table, idx);
                        items[item]++;
                    }
                }

                if (config.FiltersEnabled && !CheckTreeItem(config, items)) continue;

                frames.Add(new TreeFrame
                {
                    Advances = $"{i:N0}",
                    Jump = $"+{Jump}",
                    Animation = (os.s0 & 1 ^ os.s1 & 1) == 0 ? 'P' : 'S',
                    Shakes = shakes,
                    Item1 = items[0],
                    Item2 = items[1],
                    Item3 = items[2],
                    Item4 = items[3],
                    Item5 = items[4],
                    Item6 = items[5],
                    Item7 = items[6],
                    Item8 = items[7],
                    Seed0 = $"{os.s0:X16}",
                    Seed1 = $"{os.s1:X16}",
                });
            }
            return frames;
        });
    }

    private static int GetItemFromIndex(List<int> table, int idx)
    {
        var total = 0;
        for (var i = 0; i < table.Count; i++)
        {
            total += table[i];
            if (idx < total) return i;
        }
        throw new ArgumentOutOfRangeException($"Roll {idx} was not found in table.");
    }
}

public record TreeItemEntry
{
    public string ItemName { get; set; } = string.Empty;
    public int RollNum { get; set; } = -1;
    public bool Active { get; set; } = false;
    public int Target { get; set; } = -1;
}

public interface ITreeConfig
{
    TreeItemEntry[] TreeItems { get; set; }
}

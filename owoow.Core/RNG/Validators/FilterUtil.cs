using owoow.Core.Enums;
using PKHeX.Core;

namespace owoow.Core.RNG;

public static class FilterUtil
{
    public static HashSet<ShinyType> GetFilterShinyType(IEnumerable<object> selected)
    {
        HashSet<ShinyType> accept = [];
        foreach (var item in selected.Cast<string>())
        {
            var shiny = item switch
            {
                "Star" => ShinyType.Star,
                "Square" => ShinyType.Square,
                "Not Shiny" => ShinyType.None,
                _ => ShinyType.Any,
            };
            accept.Add(shiny);
        }
        return accept;
    }

    public static HashSet<AuraType> GetFilterAuraType(IEnumerable<object> selected)
    {
        HashSet<AuraType> accept = [];
        foreach (var item in selected.Cast<string>())
        {
            var aura = item switch
            {
                "Brilliant" => AuraType.Brilliant,
                "None" => AuraType.None,
                _ => AuraType.Any,
            };
            accept.Add(aura);
        }
        return accept;
    }
    public static AuraType GetFilterAuraType(int selected) => selected switch
    {
        1 => AuraType.Brilliant,
        2 => AuraType.None,
        _ => AuraType.Any,
    };

    public static ScaleType GetFilterScaleType(int selected) => (ScaleType)selected;
    public static HashSet<ScaleType> GetFilterScaleType(IEnumerable<object> selected)
    {
        HashSet<ScaleType> accept = [];
        foreach (var item in selected.Cast<string>())
        {
            var height = item switch
            {
                "XXXS" => ScaleType.XXXS,
                "XXS" => ScaleType.XXS,
                "XS" => ScaleType.XS,
                "S" => ScaleType.S,
                "M" => ScaleType.M,
                "L" => ScaleType.L,
                "XL" => ScaleType.XL,
                "XXL" => ScaleType.XXL,
                "XXXL" => ScaleType.XXXL,
                _ => ScaleType.Any,
            };
            accept.Add(height);
        }
        return accept;
    }

    public static HashSet<RibbonIndex> GetFilterMarkType(IEnumerable<object> selected)
    {
        HashSet<RibbonIndex> accept = [];
        foreach (var item in selected.Cast<string>())
        {
            var rib = item switch
            {
                "No Mark" => RibbonIndex.MAX_COUNT,
                "Uncommon" => RibbonIndex.MarkUncommon,
                "Time" => RibbonIndex.MarkLunchtime,
                "Weather" => RibbonIndex.MarkCloudy,
                "Fishing" => RibbonIndex.MarkFishing,
                "Rare" => RibbonIndex.MarkRare,
                "Rowdy" => RibbonIndex.MarkRowdy,
                "Absent-Minded" => RibbonIndex.MarkAbsentMinded,
                "Jittery" => RibbonIndex.MarkJittery,
                "Excited" => RibbonIndex.MarkExcited,
                "Charismatic" => RibbonIndex.MarkCharismatic,
                "Calmness" => RibbonIndex.MarkCalmness,
                "Intense" => RibbonIndex.MarkIntense,
                "Zoned-Out" => RibbonIndex.MarkZonedOut,
                "Joyful" => RibbonIndex.MarkJoyful,
                "Angry" => RibbonIndex.MarkAngry,
                "Smiley" => RibbonIndex.MarkSmiley,
                "Teary" => RibbonIndex.MarkTeary,
                "Upbeat" => RibbonIndex.MarkUpbeat,
                "Peeved" => RibbonIndex.MarkPeeved,
                "Intellectual" => RibbonIndex.MarkIntellectual,
                "Ferocious" => RibbonIndex.MarkFerocious,
                "Crafty" => RibbonIndex.MarkCrafty,
                "Scowling" => RibbonIndex.MarkScowling,
                "Kindly" => RibbonIndex.MarkKindly,
                "Flustered" => RibbonIndex.MarkFlustered,
                "Pumped-Up" => RibbonIndex.MarkPumpedUp,
                "Zero Energy" => RibbonIndex.MarkZeroEnergy,
                "Prideful" => RibbonIndex.MarkPrideful,
                "Unsure" => RibbonIndex.MarkUnsure,
                "Humble" => RibbonIndex.MarkHumble,
                "Thorny" => RibbonIndex.MarkThorny,
                "Vigor" => RibbonIndex.MarkVigor,
                "Slump" => RibbonIndex.MarkSlump,
                _ => RibbonIndex.MAX_COUNT + 1,
            };
            accept.Add(rib);
        }
        return accept;
    }

    public static string GetRibbonTitle(RibbonIndex rib) => rib switch
    {
        RibbonIndex.MarkUncommon => "the Sociable",
        RibbonIndex.MarkLunchtime => "the Peckish\nthe Sleepy\nthe Dozy\nthe Early Riser",
        RibbonIndex.MarkCloudy => "the Cloud Watcher\nthe Sodden\nthe Thunderstruck\nthe Snow Frolicker\nthe Shivering\nthe Parched\nthe Sandswept\nthe Mist Drifter",
        RibbonIndex.MarkFishing => "the Catch of the Day",
        RibbonIndex.MarkRare => "the Recluse",
        RibbonIndex.MarkRowdy => "the Rowdy",
        RibbonIndex.MarkAbsentMinded => "the Spacey",
        RibbonIndex.MarkJittery => "the Anxious",
        RibbonIndex.MarkExcited => "the Giddy",
        RibbonIndex.MarkCharismatic => "the Radiant",
        RibbonIndex.MarkCalmness => "the Serene",
        RibbonIndex.MarkIntense => "the Fiesty",
        RibbonIndex.MarkZonedOut => "the Daydreamer",
        RibbonIndex.MarkJoyful => "the Joyful",
        RibbonIndex.MarkAngry => "the Furious",
        RibbonIndex.MarkSmiley => "the Beaming",
        RibbonIndex.MarkTeary => "the Teary-Eyed",
        RibbonIndex.MarkUpbeat => "the Chipper",
        RibbonIndex.MarkPeeved => "the Grumpy",
        RibbonIndex.MarkIntellectual => "the Scholar",
        RibbonIndex.MarkFerocious => "the Rampaging",
        RibbonIndex.MarkCrafty => "the Opportunist",
        RibbonIndex.MarkScowling => "the Stern",
        RibbonIndex.MarkKindly => "the Kindhearted",
        RibbonIndex.MarkFlustered => "the Easily Flustered",
        RibbonIndex.MarkPumpedUp => "the Driven",
        RibbonIndex.MarkZeroEnergy => "the Apathetic",
        RibbonIndex.MarkPrideful => "the Arrogant",
        RibbonIndex.MarkUnsure => "the Reluctant",
        RibbonIndex.MarkHumble => "the Humble",
        RibbonIndex.MarkThorny => "the Pompous",
        RibbonIndex.MarkVigor => "the Lively",
        RibbonIndex.MarkSlump => "the Worn-Out",
        _ => string.Empty
    };
}

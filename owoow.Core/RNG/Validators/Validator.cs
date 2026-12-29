using NLog.Targets;
using owoow.Core.Enums;
using owoow.Core.RNG.Generators.Item;
using PKHeX.Core;

namespace owoow.Core.RNG.Validators
{
    public static class Validator
    {
        public static bool CheckIsAura(bool aura, HashSet<AuraType> targets)
        {
            if (targets.Count == 0) return true;
            foreach (AuraType target in targets)
            {
                if (CheckIsAura(aura, target)) return true;
            }
            return false;
        }

        public static bool CheckIsAura(bool aura, AuraType target) => target switch
        {
            AuraType.None => !aura,
            AuraType.Brilliant => aura,
            _ => true,
        };

        public static bool CheckNature(string nature, Nature target) => nature == "Sync" || target == Nature.Random || nature == Util.Natures[(int)target];

        public static bool CheckEC(uint ec, bool rare) => !rare || (rare && ec % 100 == 0);

        public static bool CheckIsShiny(uint xor, HashSet<ShinyType> targets)
        {
            if (targets.Count == 0) return true;
            foreach (ShinyType target in targets)
            {
                if (CheckIsShiny(xor, target)) return true;
            }
            return false;
        }
        public static bool CheckIsShiny(uint xor, ShinyType target) => target switch
        {
            ShinyType.Square => xor == 0,
            ShinyType.Star => xor > 0 && xor < 16,
            ShinyType.None => xor >= 16,
            _ => true,
        };

        public static bool CheckHeight(uint height, HashSet<ScaleType> targets)
        {
            if (targets.Count == 0) return true;

            foreach (ScaleType target in targets)
            {
                if (CheckHeight(height, target)) return true;
            }
            return false;
        }

        public static bool CheckHeight(uint height, ScaleType target) => target switch
        {
            ScaleType.XXXS => height == 0,
            ScaleType.XXS => height >= 1 && height <= 24,
            ScaleType.XS => height >= 25 && height <= 59,
            ScaleType.S => height >= 60 && height <= 99,
            ScaleType.M => height >= 100 && height <= 155,
            ScaleType.L => height >= 156 && height <= 195,
            ScaleType.XL => height >= 196 && height <= 230,
            ScaleType.XXL => height >= 231 && height <= 254,
            ScaleType.XXXL => height == 255,
            ScaleType.MinOrMax => height == 0 || height == 255,
            _ => true,
        };

        public static bool CheckMark(RibbonIndex mark, HashSet<RibbonIndex> target)
        {
            if (target.Count == 0 || target.Contains(RibbonIndex.MAX_COUNT + 1)) return true; // Ignore
            return target.Contains(mark);
        }

        public static bool CheckLotoIDResult(LotoIDTargetType result, LotoIDTargetType target) => target == result || target == LotoIDTargetType.Any;

        public static bool CheckCramomaticResult(CramomaticGenerateType item, CramomaticTargetType target, bool isSafari = false) => target switch
        {
            CramomaticTargetType.SportBall => item is CramomaticGenerateType.SportSafari && !isSafari,
            CramomaticTargetType.SafariBall => item is CramomaticGenerateType.SportSafari && isSafari,
            CramomaticTargetType.ApricornBall => item is CramomaticGenerateType.Apricorn,
            CramomaticTargetType.ShopBall =>
                item is CramomaticGenerateType.Shop1 or CramomaticGenerateType.Shop2 or CramomaticGenerateType.GreatBall or CramomaticGenerateType.PokeBall,
            CramomaticTargetType.StarSweet => item is CramomaticGenerateType.StarSweet,
            CramomaticTargetType.RibbonSweet => item is CramomaticGenerateType.RibbonSweet,
            CramomaticTargetType.StrawberrySweet => item is CramomaticGenerateType.StrawberrySweet,
            _ => true,
        };

        public static bool CheckSuccessType(bool success, SuccessType target) => target switch
        {
            SuccessType.Yes => success,
            SuccessType.No => !success,
            _ => true,
        };

        public static bool CheckTreeItem(ITreeConfig cfg, int[] items)
        {
            for (var i = 0; i < items.Length; i++)
            {
                var tgt = cfg.TreeItems[i];
                var got = items[i];
                if (tgt.Active && got < tgt.Target) return false;
            }
            return true;
        }
    }
}

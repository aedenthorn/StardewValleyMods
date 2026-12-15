using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Tools;

namespace BundlesFromChests
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Tool), nameof(Tool.isHeavyHitter))]
        public class Tool_isHeavyHitter_Patch
        {
            public static bool Prefix(Tool __instance)
            {
                if (!Config.ModEnabled || __instance is not Hoe || (Config.ModKey != SButton.None && (SHelper.Input.IsDown(Config.ModKey) == Config.ModKeyDisables)))
                    return true;
                return false;
            }
        }
    }
}
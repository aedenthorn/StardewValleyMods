using HarmonyLib;
using StardewValley;

namespace CLCSharp
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(ArgUtility), nameof(ArgUtility.SplitBySpaceQuoteAware))]
        public static class ArgUtility_SplitBySpaceQuoteAware_Patch
        {
            public static bool Prefix(string input, ref string[] __result)
            {
                if (!Config.ModEnabled || !input.StartsWith("csharp "))
                    return true;
                __result = input.Split(' ', 2);
                return false;
            }
        }
    }
}
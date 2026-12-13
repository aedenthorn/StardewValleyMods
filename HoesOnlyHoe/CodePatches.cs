using HarmonyLib;
using StardewValley;
using StardewValley.Inventories;
using StardewValley.Locations;
using StardewValley.Tools;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace HoesOnlyHoe
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Tool), nameof(Tool.isHeavyHitter))]
        public class Tool_isHeavyHitter_Patch
        {
            public static bool Prefix(Tool __instance)
            {
                if (!Config.ModEnabled || __instance is not Hoe)
                    return true;
                return false;
            }
        }
    }
}
using HarmonyLib;
using StardewValley.Inventories;
using StardewValley.Locations;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace UnLostItemsShop
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Woods), "UpdateLostItemsShopTile")]
        public class Woods_UpdateLostItemsShopTile_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling Woods.UpdateLostItemsShopTile");
                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is MethodInfo mi && mi == AccessTools.Method(typeof(IInventory), nameof(IInventory.HasAny)))
                    {
                        SMonitor.Log($"adding method to replace showing shop");
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(ShowShop))));
                    }
                }

                return codes.AsEnumerable();
            }
        }
    }
}
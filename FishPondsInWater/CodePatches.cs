using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Inventories;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace FishPondsInWater
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(GameLocation), nameof(GameLocation.buildStructure))]
        public class GameLocation_buildStructure_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling GameLocation.buildStructure");
                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is MethodInfo mi && mi == AccessTools.Method(typeof(GameLocation), nameof(GameLocation.isBuildable)))
                    {
                        SMonitor.Log($"adding method to override is buildable");
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(IsBuildable))));
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Ldarg_1));
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Ldarg_0));
                        i += 4;
                    }
                }

                return codes.AsEnumerable();
            }
            public static void Prefix()
            {
                checking.Value = true;
                waterTile.Value = false;
            }
            public static void Postfix()
            {
                checking.Value = false;
                waterTile.Value = false;
            }
        }
        [HarmonyPatch(typeof(GameLocation), nameof(GameLocation.isWaterTile))]
        public class GameLocation_isWaterTile_Patch
        {
            public static void Postfix(bool __result)
            {
                if (!Config.ModEnabled || !checking.Value)
                    return;
                waterTile.Value = __result;
            }
        }

    }
}
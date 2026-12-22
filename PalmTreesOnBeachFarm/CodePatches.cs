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

namespace PalmTreesOnBeachFarm
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(GameLocation), nameof(GameLocation.spawnWeedsAndStones))]
        public class GameLocation_spawnWeedsAndStones_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling GameLocation.spawnWeedsAndStones");
                var codes = new List<CodeInstruction>(instructions);
                CodeInstruction code = null;
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is FieldInfo fi && fi == AccessTools.Field(typeof(GameLocation), nameof(GameLocation.terrainFeatures)) && codes[i + 1].opcode == OpCodes.Ldloc_S)
                    {
                        code = codes[i + 1];
                    }
                    if (code is not null && codes[i].operand is MethodInfo mi && mi == AccessTools.Method(typeof(Random), nameof(Random.Next), new Type[] { typeof(int) }) && codes[i - 1].opcode == OpCodes.Ldc_I4_3)
                    {
                        SMonitor.Log($"adding method to change tree type");
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(ChangeTreeType))));
                        codes.Insert(i + 1, new CodeInstruction(code.opcode, code.operand));
                        codes.Insert(i + 1, new CodeInstruction(OpCodes.Ldarg_0));
                        i += 4;
                    }
                }

                return codes.AsEnumerable();
            }
        }

    }
}
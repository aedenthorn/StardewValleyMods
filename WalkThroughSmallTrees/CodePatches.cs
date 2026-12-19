using HarmonyLib;
using Microsoft.Xna.Framework;
using Newtonsoft.Json.Linq;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace WalkThroughSmallTrees
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(GameLocation), "_TestCornersTiles")]
        public static class GameLocation__TestCornersTiles_Patch
        {
            public static void Prefix()
            {
                whichCollided.Value = -1;
            }
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling GameLocation._TestCornersTiles");
                var codes = new List<CodeInstruction>(instructions);
                int count = 0;
                for (int i = 0; i < codes.Count - 1; i++)
                {
                    if (codes[i].opcode == OpCodes.Ldc_I4_1 && codes[i + 1].opcode == OpCodes.Ret)
                    {
                        SMonitor.Log($"adding method to set corner collided");
                        codes.Insert(i + 1, new(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(SetCornerCollided))));
                        codes.Insert(i + 1, new(OpCodes.Ldc_I4, count++));
                        i += 1;
                    }
                }

                return codes.AsEnumerable();
            }
            public static void Postfix(GameLocation __instance, Vector2 top_right, Vector2 top_left, Vector2 bottom_right, Vector2 bottom_left, Vector2 top_mid, Vector2 bottom_mid, ref bool __result)
            {
                if (!Config.ModEnabled || !__result || whichCollided.Value < 0)
                    return;
                Vector2 tile = whichCollided.Value switch
                {
                    0 => top_right,
                    1 => top_left,
                    2 => bottom_left,
                    3 => bottom_right,
                    4 => top_mid,
                    5 => bottom_mid,
                    _ => Vector2.Zero
                };
                if(!__instance.terrainFeatures.TryGetValue(tile, out var tf) || tf is not Tree tree || tree.growthStage.Value > Config.MaxGrowthStage)
                    return;
                if (Config.Shake && tree.growthStage.Value >= 3 && !tree.stump.Value)
                {
                    tree.shake(tree.Tile, false);
                }
                __result = false;
            }
        }
        [HarmonyPatch(typeof(Tree), nameof(Tree.draw))]
        public static class Tree_draw__Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling Tree.draw");
                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is MethodInfo mi && mi == AccessTools.PropertyGetter(typeof(Rectangle), nameof(Rectangle.Bottom)))
                    {
                        SMonitor.Log($"adding method to change draw layer");
                        codes.Insert(i + 1, new(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(AdjustDrawPos))));
                        codes.Insert(i + 1, new(OpCodes.Ldarg_0));
                        break;
                    }
                }

                return codes.AsEnumerable();
            }
        }
    }
}
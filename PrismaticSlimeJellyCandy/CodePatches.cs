using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Locations;
using StardewValley.Monsters;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace PrismaticSlimeJellyCandy
{
    public partial class ModEntry
    {

        [HarmonyPatch(typeof(MineShaft), "populateLevel")]
        public static class MineShaft_populateLevel_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling MineShaft_populateLevel");
                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is string str && str == "Wizard2" && codes[i + 1].operand is MethodInfo mi && mi == AccessTools.Method(typeof(FarmerTeam), nameof(FarmerTeam.SpecialOrderActive)))
                    {
                        SMonitor.Log($"adding override for special order active and prismatic chance");
                        codes.Insert(i + 2, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(OverrideSpecialOrderActive))));
                        codes.Insert(i - 3, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(MultiplyPrismaticChance))));
                        break;
                    }
                }

                return codes.AsEnumerable();
            }

        }

        [HarmonyPatch(typeof(GreenSlime), new Type[] { typeof(Vector2), typeof(int) })]
        [HarmonyPatch(MethodType.Constructor)]
        public static class GreenSlime_Patch
        {
            public static void Postfix(GreenSlime __instance)
            {
                if (!Config.ModEnabled || Game1.random.NextDouble() > Math.Max(0.01, 0.012 + Game1.player.DailyLuck / 10.0) * Config.AquaSlimeChanceMult)
                    return;
                __instance.color.Value = new Color(0, 255, 200);
                __instance.Health *= 2;
                __instance.objectsToDrop.Clear();
                if (Game1.random.NextDouble() < 0.02)
                {
                    __instance.objectsToDrop.Add("394");
                }
                if (Game1.random.NextDouble() < 0.02)
                {
                    __instance.objectsToDrop.Add("60");
                }
                if (Game1.random.NextDouble() < 0.02)
                {
                    __instance.objectsToDrop.Add("62");
                }
                if (Game1.random.NextDouble() < 0.01)
                {
                    __instance.objectsToDrop.Add("797");
                }
                if (Game1.random.NextDouble() < 0.03 && Game1.MasterPlayer.mailReceived.Contains("slimeHutchBuilt"))
                {
                    __instance.objectsToDrop.Add("413");
                }
                while (Game1.random.NextBool())
                {
                    __instance.objectsToDrop.Add("766");
                }
            }
        }
    }
}
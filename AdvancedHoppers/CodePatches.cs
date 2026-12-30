
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading.Tasks;
using Object = StardewValley.Object;

namespace AdvancedHoppers
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Chest), nameof(Chest.draw), new Type[] { typeof(SpriteBatch), typeof(int), typeof(int), typeof(float) })]
        public static class Chest_draw_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling Chest.draw");

                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is MethodInfo mi && mi == typeof(ParsedItemData).GetMethod(nameof(ParsedItemData.GetTexture)))
                    {
                        SMonitor.Log("Adding check for rotated hoppers");
                        codes[i].opcode = OpCodes.Call;
                        codes[i].operand = AccessTools.Method(typeof(ModEntry), nameof(ModEntry.GetHopperTexture));
                        codes.Insert(i, new CodeInstruction(OpCodes.Ldarg_0));
                    }
                }

                return codes.AsEnumerable();
            }
        }
        [HarmonyPatch(typeof(Chest), nameof(Chest.CheckAutoLoad))]
        public static class Chest_CheckAutoLoad_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling Chest.CheckAutoLoad");

                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is ConstructorInfo ci && ci == typeof(Vector2).GetConstructor(new Type[] { typeof(float), typeof(float) }))
                    {
                        SMonitor.Log("Adding check for rotated hoppers");

                        codes.Insert(i + 1, new(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(ModEntry.GetOffsetVector))));
                        codes.Insert(i + 1, new(OpCodes.Ldarg_0));
                        i += 2;
                    }
                }

                return codes.AsEnumerable();
            }
        }
        [HarmonyPatch(typeof(Object), nameof(Object.AttemptAutoLoad), new Type[] { typeof(Farmer) })]
        public static class Object_AttemptAutoLoad_Patch
        {
            public static bool Prefix(Object __instance, Farmer who, ref Task<bool> __result)
            {
                if (!Config.ModEnabled || __instance.Location is not GameLocation location)
                    return true;
                for(int i = 0; i < 4; i++)
                {
                    var v = Offsets[i];
                    if (location.objects.TryGetValue(__instance.TileLocation + v, out var fromObj) && fromObj is Chest chest && chest.specialChestType.Value == Chest.SpecialChestTypes.AutoLoader)
                    {
                        if (!chest.modData.TryGetValue(rotateKey, out string r) && i != 0)
                            continue;
                        if (int.Parse(r ?? "0") != i)
                            continue;
                        TaskCompletionSource<bool> taskSource = new TaskCompletionSource<bool>();
                        chest.GetMutex().RequestLock(delegate
                        {
                            try
                            {
                                chest.GetMutex().ReleaseLock();
                                bool loaded = __instance.AttemptAutoLoad(chest.Items, who);
                                taskSource.SetResult(loaded);
                            }
                            catch (Exception ex)
                            {
                                taskSource.SetException(ex);
                            }
                        }, null);
                        __result = taskSource.Task;
                    }
                }
                __result ??= Task.FromResult<bool>(false);
                return false;
            }
        }

    }
}
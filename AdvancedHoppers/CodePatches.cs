
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.GameData.Machines;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Menus;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading.Tasks;
using xTile.Dimensions;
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
                if (!autoChests.ContainsKey(__instance))
                    autoChests[__instance] = new();
                for (int i = 0; i < 4; i++)
                {
                    var v = OffsetsToHopper[i];
                    if (location.objects.TryGetValue(__instance.TileLocation + v, out var fromObj) && fromObj is Chest chest && chest.specialChestType.Value == Chest.SpecialChestTypes.AutoLoader && !chest.modData.ContainsKey(reverseKey))
                    {
                        if (!RightDirection(chest, i))
                            continue;
                        autoChests[__instance].Add(chest);
                        TaskCompletionSource<bool> taskSource = new TaskCompletionSource<bool>();
                        __result = taskSource.Task;
                    }
                }
                __result ??= Task.FromResult<bool>(false);
                return false;
            }

        }
        [HarmonyPatch(typeof(Object), nameof(Object.minutesElapsed))]
        public static class Object_minutesElapsed_Patch
        {
            public static void Prefix(Object __instance, int minutes)
            {
                if (!Config.ModEnabled || __instance is not Chest chest || chest.SpecialChestType is not Chest.SpecialChestTypes.AutoLoader || chest.Location is not GameLocation location || chest.modData.ContainsKey(reverseKey))
                    return;
                chest.CheckAutoLoad(Game1.MasterPlayer);
                var v = OffsetsFromHopper[GetDirection(chest)];
                if (location.objects.TryGetValue(__instance.TileLocation + v, out var fromObj) && fromObj is Object obj && obj.modData.TryGetValue(recipeKey, out var recipe))
                {
                    TryCraftRecipe(location, obj, recipe, minutes);
                }
            }

        }
        [HarmonyPatch(typeof(Chest), nameof(Chest.addItem))]
        public static class Chest_addItem_Patch
        {
            public static void Postfix(Chest __instance)
            {
                if (!Config.ModEnabled || __instance.Location is not GameLocation location || __instance.specialChestType.Value != Chest.SpecialChestTypes.AutoLoader || __instance.modData.ContainsKey(reverseKey))
                    return;
                var v = OffsetsFromHopper[GetDirection(__instance)];

                if (location.objects.TryGetValue(__instance.TileLocation + v, out var fromObj) && fromObj is Object obj && obj.modData.TryGetValue(recipeKey, out var recipe))
                {
                    TryCraftRecipe(location, obj, recipe, 0);
                }
            }
        }
        [HarmonyPatch(typeof(Workbench), nameof(Workbench.checkForAction))]
        public static class Workbench_checkForAction_Patch
        {
            public static void Postfix(Workbench __instance, bool justCheckingForActivity)
            {
                if (!Config.ModEnabled || justCheckingForActivity)
                    return;
                craftingStation.Value = __instance;
            }
        }
        [HarmonyPatch(typeof(Torch), nameof(Torch.checkForAction))]
        public static class Torch_checkForAction_Patch
        {
            public static void Postfix(Torch __instance, Farmer who, bool justCheckingForActivity)
            {
                if (!Config.ModEnabled || justCheckingForActivity || __instance.QualifiedItemId != "(BC)278")
                    return;
                craftingStation.Value = __instance;
            }
        }
        [HarmonyPatch(typeof(Torch), new Type[] { typeof(string), typeof(bool) })]
        [HarmonyPatch(MethodType.Constructor)]
        public static class Torch_Patch
        {
            public static void Postfix(Torch __instance)
            {
                if (!Config.ModEnabled || __instance.QualifiedItemId != "(BC)278" || !__instance.modData.ContainsKey(recipeKey))
                    return;
                __instance.destroyOvernight = false;
            }
        }
        [HarmonyPatch(typeof(CraftingPage), nameof(CraftingPage.receiveLeftClick))]
        public static class CraftingPage_receiveLeftClick_Patch
        {
            public static bool Prefix(CraftingPage __instance, int x, int y)
            {
                if (!Config.ModEnabled || craftingStation.Value is null || !SHelper.Input.IsDown(Config.CraftModKey))
                    return true;
                foreach (var kvp in __instance.pagesOfCraftingRecipes[__instance.currentCraftingPage])
                {
                    if (kvp.Key.containsPoint(x, y, 4))
                    {
                        Game1.playSound("grassyStep");
                        if(craftingStation.Value.modData.TryGetValue(recipeKey, out var oldRecipe) && oldRecipe == kvp.Value.name)
                        {
                            craftingStation.Value.modData.Remove(recipeKey);
                        }
                        else
                        {
                            craftingStation.Value.modData[recipeKey] = kvp.Value.name;
                        }
                        return false;
                    }
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(ClickableTextureComponent), nameof(ClickableTextureComponent.draw), new Type[] { typeof(SpriteBatch), typeof(Color), typeof(float), typeof(int), typeof(int), typeof(int) })]
        public static class CraftingPage_draw_Patch
        {
            public static void Prefix(ClickableTextureComponent __instance, ref Color c)
            {
                if (!Config.ModEnabled || Game1.activeClickableMenu is not CraftingPage page || craftingStation.Value is null || !craftingStation.Value.modData.TryGetValue(recipeKey, out var recipe) || page.pagesOfCraftingRecipes[page.currentCraftingPage].FirstOrDefault(kvp => kvp.Key == __instance).Value?.name != recipe)
                    return;
                c *= (float)(Math.Sin(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 250) + 3) / 4f;
            }
        }

        public static PerScreen<Chest> checkingChest = new();

        [HarmonyPatch(typeof(Object), nameof(Object.onReadyForHarvest))]
        public static class Object_onReadyForHarvest_Patch
        {
            public static void Postfix(Object __instance)
            {
                if (!Config.ModEnabled || __instance.Location is not GameLocation location)
                    return;
                for (int i = 0; i < 4; i++)
                {
                    var v = OffsetsToHopper[i];
                    if (location.objects.TryGetValue(__instance.TileLocation + v, out var fromObj) && fromObj is Chest chest && chest.specialChestType.Value == Chest.SpecialChestTypes.AutoLoader && chest.modData.ContainsKey(reverseKey))
                    {
                        if (!RightDirection(chest, i))
                            continue;
                        chest.GetMutex().RequestLock(delegate
                        {
                            try
                            {
                                chest.GetMutex().ReleaseLock();
                                checkingChest.Value = chest;
                                AccessTools.Method(typeof(Object), "CheckForActionOnMachine").Invoke(__instance, new object[] { Game1.MasterPlayer, false });

                                if(!pushChests.Contains(chest))
                                    pushChests.Add(chest);
                            }
                            catch(Exception ex)
                            {
                                SMonitor.Log(ex.ToString());
                            }
                            checkingChest.Value = null;
                        }, null);
                    }
                }
            }
        }
        //[HarmonyPatch(typeof(Object), nameof(Object.getScale))]
        //public static class Object_getScale_Patch
        //{
        //    public static void Postfix(Object __instance)
        //    {
        //        if (!Config.ModEnabled || __instance.heldObject.Value is null || __instance.MinutesUntilReady <= 0 || __instance.readyForHarvest.Value || __instance.showNextIndex.Value || !__instance.GetMachineData().ShowNextIndexWhileWorking)
        //            return;
        //        __instance.showNextIndex.Value = true;
        //    }
        //}
        [HarmonyPatch(typeof(Farmer), nameof(Farmer.addItemToInventoryBool))]
        public static class Farmer_addItemToInventoryBool_Patch
        {
            public static bool Prefix(Item item, ref bool __result)
            {
                if (!Config.ModEnabled || checkingChest.Value is not Chest chest)
                    return true;
                var rest = chest.addItem(item);
                if (rest == null)
                    __result = true;
                return false;
            }
        }
        [HarmonyPatch(typeof(Game1), nameof(Game1.playSound), new Type[] { typeof(string), typeof(int?) })]
        public static class Game1_playSound_Patch
        {
            public static bool Prefix(string cueName)
            {
                if (!Config.ModEnabled || checkingChest.Value is not Chest chest)
                    return true;
                chest.Location?.playSound(cueName);
                return false;
            }
        }
        [HarmonyPatch(typeof(Game1), nameof(Game1.showRedMessage))]
        public static class Game1_showRedMessage_Patch
        {
            public static bool Prefix(ref string message)
            {
                if (!Config.ModEnabled || checkingChest.Value is not Chest chest)
                    return true;
                if (Config.MessageWhenFull)
                {
                    message = string.Format(SHelper.Translation.Get("full-loc-x-y"), chest.Location?.Name, chest.TileLocation.X, chest.TileLocation.Y);
                    return true;
                }
                return false;
            }
        }
    }
}
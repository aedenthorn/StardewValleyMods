using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.GameData.Machines;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using Object = StardewValley.Object;

namespace BigCraftables
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Object), nameof(Object.draw), new Type[] { typeof(SpriteBatch), typeof(int), typeof(int), typeof(float) })]
        public class Object_draw_Patch
        {
            public static bool Prefix(Object __instance, SpriteBatch spriteBatch, int x, int y, float alpha)
            {

                if(!Config.ModEnabled)
                    return true;
                if (__instance.modData.TryGetValue(bigKey, out var path))
                {
                    if (path.StartsWith(":"))
                        return false;

                    Vector2 position = Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(x * 64), (float)(y * 64 - 128)));

                    float draw_layer = Math.Max(0f, (float)((y + 1) * 64 - 24) / 10000f) + (float)x * 1E-05f;
                    int offset = 0;
                    if (__instance.showNextIndex.Value)
                    {
                        offset = 1;
                    }
                    if (!Game1.content.DoesAssetExist<Texture2D>(path))
                    {
                        __instance.modData.Remove(bigKey);
                        return true;
                    }
                    var texture = SHelper.GameContent.Load<Texture2D>(path);
                    spriteBatch.Draw(texture, position, new Rectangle(offset * 32, 0, 32, 64), Color.White * alpha, 0, Vector2.Zero, 4f, SpriteEffects.None, draw_layer);
                    if (__instance.readyForHarvest.Value)
                    {
                        float base_sort = (float)((y + 1) * 64) / 10000f + __instance.TileLocation.X / 50000f;
                        if (__instance.IsTapper() || __instance.QualifiedItemId.Equals("(BC)MushroomLog"))
                        {
                            base_sort += 0.02f;
                        }
                        float yOffset = 4f * (float)Math.Round(Math.Sin(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 250.0), 2);
                        var X = x * 64 + 32;
                        var Y = y * 64 - 16;
                        spriteBatch.Draw(Game1.mouseCursors, Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(X - 8), (float)(Y - 96 - 16) + yOffset)), new Microsoft.Xna.Framework.Rectangle?(new Rectangle(141, 465, 20, 24)), Color.White * 0.75f, 0f, Vector2.Zero, 4f, SpriteEffects.None, base_sort + 1E-06f);
                        if (__instance.heldObject.Value != null)
                        {
                            ParsedItemData heldItemData2 = ItemRegistry.GetDataOrErrorItem(__instance.heldObject.Value.QualifiedItemId);
                            Texture2D texture3 = heldItemData2.GetTexture();
                            ColoredObject coloredObj = __instance.heldObject.Value as ColoredObject;
                            if (coloredObj != null)
                            {
                                coloredObj.drawInMenu(spriteBatch, Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(X), (float)(Y) - 96f - 8f + yOffset)), 1f, 0.75f, base_sort + 1.1E-05f);
                                return false;
                            }
                            spriteBatch.Draw(texture3, Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(X + 32), (float)(Y - 64 - 8) + yOffset)), new Microsoft.Xna.Framework.Rectangle?(heldItemData2.GetSourceRect(0, null)), Color.White * 0.75f, 0f, new Vector2(8f, 8f), 4f, SpriteEffects.None, base_sort + 1E-05f);
                            if (__instance.heldObject.Value.Stack > 1)
                            {
                                __instance.heldObject.Value.DrawMenuIcons(spriteBatch, Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(X), (float)(Y - 64 - 32) + yOffset - 4f)), 1f, 1f, base_sort + 1.2E-05f, StackDrawType.Draw, Color.White);
                                return false;
                            }
                            if (__instance.heldObject.Value.Quality > 0)
                            {
                                __instance.heldObject.Value.DrawMenuIcons(spriteBatch, Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(X), (float)(Y - 64 - 32) + yOffset - 4f)), 1f, 1f, base_sort + 1.2E-05f, StackDrawType.HideButShowQuality, Color.White);
                            }
                        }
                    }
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(Object), nameof(Object.placementAction))]
        public class Object_placementAction_Patch
        {
            public static void Postfix(Object __instance, GameLocation location, int x, int y, Farmer who)
            {

                if(!Config.ModEnabled || !BigCraftableDictionary.TryGetValue(__instance.QualifiedItemId, out var data))
                    return;
                x /= 64;
                y /= 64;
                if(IsMain(location, __instance.QualifiedItemId, x, y))
                {
                    SetMain(location, __instance, data.TexturePath, x, y);
                }
                else if(TryGetMain(location, __instance.QualifiedItemId, x, y, out var X, out var Y))
                {
                    SetMain(location, location.Objects[new(X, Y)], data.TexturePath, X, Y);
                }
            }
        }
        [HarmonyPatch(typeof(Object), nameof(Object.GetMachineData))]
        public class Object_GetMachineData_Patch
        {
            public static void Postfix(Object __instance, ref MachineData __result)
            {

                if(!Config.ModEnabled || __result is null || !BigCraftableDictionary.TryGetValue(__instance.QualifiedItemId, out var template) || !__instance.modData.TryGetValue(bigKey, out var data))
                    return;
                if (data.StartsWith(":"))
                {
                    __result = null;
                    return;
                }
                if(template.Data is null)
                {
                    MachineData newData = new();
                    foreach(var fi in typeof(MachineData).GetFields())
                    {
                        if(fi.Name == "OutputRules")
                        {
                            List<MachineOutputRule> oldRules = (List<MachineOutputRule>)fi.GetValue(__result);
                            List<MachineOutputRule> newRules = new();
                            foreach(var oldRule in oldRules)
                            {
                                MachineOutputRule newRule = new();
                                foreach (var fi2 in typeof(MachineOutputRule).GetFields())
                                {
                                    if (fi2.Name == "Triggers")
                                    {
                                        List<MachineOutputTriggerRule> oldTriggers = (List<MachineOutputTriggerRule>)fi2.GetValue(oldRule);
                                        List<MachineOutputTriggerRule> newTriggers = new();
                                        foreach (var t in oldTriggers)
                                        {
                                            MachineOutputTriggerRule newTrigger = new();
                                            foreach (var pi in typeof(MachineOutputTriggerRule).GetProperties())
                                            {
                                                var prop = pi.GetValue(t);
                                                if (pi.Name == "RequiredCount")
                                                {
                                                    prop = (int)prop * Config.BigMult;
                                                }
                                                pi.SetValue(newTrigger, prop);
                                            }
                                            newTriggers.Add(newTrigger);
                                        }
                                        fi2.SetValue(newRule, newTriggers);
                                    }
                                    else if (fi2.Name == "MinutesUntilReady")
                                    {
                                        fi2.SetValue(newRule, 10);
                                    }
                                    else if (fi2.Name == "DaysUntilReady")
                                    {
                                        fi2.SetValue(newRule, -1);
                                    }
                                    else
                                    {
                                        fi2.SetValue(newRule, fi2.GetValue(oldRule));
                                    }
                                }
                                newRules.Add(newRule);
                            }
                            fi.SetValue(newData, newRules);
                        }
                        else
                        {
                            fi.SetValue(newData, fi.GetValue(__result));
                        }
                    }
                    template.Data = newData;
                }
                __result = template.Data;
             }
        }
        [HarmonyPatch(typeof(Object), nameof(Object.performRemoveAction))]
        public class Object_performRemoveAction_Patch
        {
            public static void Prefix(Object __instance)
            {

                if(!Config.ModEnabled || __instance.Location is not GameLocation l || !BigCraftableDictionary.ContainsKey(__instance.QualifiedItemId) || !__instance.modData.TryGetValue(bigKey, out var data))
                    return;
                var tile = GetBigLocation(__instance, data);
                var obj = __instance.TileLocation == tile ? __instance : l.Objects[tile];
                if (obj.readyForHarvest.Value)
                {
                    l.debris.Add(new Debris(obj.heldObject.Value, __instance.TileLocation * 64f + new Vector2(32f, 32f)));
                    obj.heldObject.Value = null;
                }
                RemoveBig(l, tile);
            }
        }
        [HarmonyPatch(typeof(MachineDataUtility), nameof(MachineDataUtility.GetOutputItem))]
        public class MachineDataUtility_GetOutputItem_Patch
        {
            public static void Postfix(Object machine, ref Item __result)
            {

                if(!Config.ModEnabled || !BigCraftableDictionary.ContainsKey(machine.QualifiedItemId) || !machine.modData.TryGetValue(bigKey, out var data))
                    return;
                if (data.StartsWith(":"))
                {
                    __result = null;
                    return;
                }
                __result.Stack *= Config.BigMult;
            }
        }
        [HarmonyPatch(typeof(Object), nameof(Object.performObjectDropInAction))]
        public class Object_performObjectDropInAction_Patch
        {
            public static bool Prefix(Object __instance, Item dropInItem, bool probe, Farmer who, bool returnFalseIfItemConsumed, ref bool __result)
            {

                if(!Config.ModEnabled || !BigCraftableDictionary.ContainsKey(__instance.QualifiedItemId) || !__instance.modData.TryGetValue(bigKey, out var data) || !data.StartsWith(":"))
                    return true;
                var tile = GetTile(data);
                if(__instance.Location?.Objects.TryGetValue(tile, out var main) != true)
                {
                    RemoveBig(__instance.Location, tile);
                    return true;
                }
                __result = main.performObjectDropInAction(dropInItem, probe, who, returnFalseIfItemConsumed);
                return false;
            }
        }
        [HarmonyPatch(typeof(Utility), nameof(Utility.canGrabSomethingFromHere))]
        public class Utility_canGrabSomethingFromHere_Patch
        {
            public static bool Prefix(ref int x, ref int y, Farmer who, ref bool __result)
            {
                if (!Config.ModEnabled || !Game1.currentLocation.Objects.TryGetValue(new Vector2(x / 64, y / 64), out var obj) || !obj.modData.TryGetValue(bigKey, out var data) || !data.StartsWith(":"))
                    return true;
                var tile = GetTile(data);
                if(Game1.currentLocation.Objects.TryGetValue(tile, out var main) != true)
                {
                    RemoveBig(Game1.currentLocation, tile);
                    return true;
                }
                __result = Utility.canGrabSomethingFromHere((int)tile.X, (int)tile.Y, who);
                return false;
            }
        }
        [HarmonyPatch(typeof(GameLocation), nameof(GameLocation.checkAction))]
        public class GameLocation_checkAction_Patch
        {
            public static bool Prefix(GameLocation __instance, xTile.Dimensions.Location tileLocation, xTile.Dimensions.Rectangle viewport, Farmer who, ref bool __result)
            {
                if(!Config.ModEnabled || !__instance.Objects.TryGetValue(new Vector2(tileLocation.X, tileLocation.Y), out var obj) || !BigCraftableDictionary.ContainsKey(obj.QualifiedItemId) || !obj.modData.TryGetValue(bigKey, out var data) || !data.StartsWith(":"))
                    return true;
                var tile = GetTile(data);
                if(obj.Location?.Objects.TryGetValue(tile, out var main) != true)
                {
                    RemoveBig(obj.Location, tile);
                    return true;
                }
                __result = __instance.checkAction(new xTile.Dimensions.Location((int)tile.X, (int)tile.Y), viewport, who);
                return false;
            }
        }
    }
}
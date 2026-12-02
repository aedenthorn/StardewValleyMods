using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Menus;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace FishTankCapacity
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(ShopMenu), nameof(ShopMenu.draw), new Type[] { typeof(SpriteBatch) })]
        public static class ShopMenu_draw_Patch
        {
            public static void Postfix(ShopMenu __instance, SpriteBatch b)
            {
                if (!Config.ModEnabled || __instance.source is not FishTankFurniture ftf || __instance.hoveredItem is not Item item || ftf.GetCategoryFromItem(item) is not FishTankFurniture.FishTankCategories.Decoration)
                    return;
                
            }
        }
        private static bool skip = false;

        [HarmonyPatch(typeof(FishTankFurniture), nameof(FishTankFurniture.GetCapacityForCategory))]
        public static class FishTankFurniture_GetCapacityForCategory_Patch
        {
            public static void Postfix(FishTankFurniture __instance, FishTankFurniture.FishTankCategories category, ref int __result)
            {
                if(!Config.ModEnabled)
                    return;
                if (Config.UnlimitedCapacity)
                {
                    __result = int.MaxValue;
                }
                else if(Config.CustomCapacities.TryGetValue(__instance.ItemId, out var cap))
                {
                    __result = cap;
                }
                else
                {
                    __result = (int)Math.Round(__result * Config.CapacityMultiplier);
                }
            }
        }
        [HarmonyPatch(typeof(FishTankFurniture), nameof(FishTankFurniture.CanBeDeposited))]
        public static class FishTankFurniture_CanBeDeposited_Patch
        {
            public static bool Prefix(FishTankFurniture __instance, ref bool __result)
            {
                if (skip || !Config.ModEnabled || !SHelper.Input.IsDown(Config.ModKey))
                    return true;
                __result = true;
                return false;
            }
        }
        [HarmonyPatch(typeof(FishTankFurniture), nameof(FishTankFurniture.GetCategoryFromItem))]
        public static class FishTankFurniture_GetCategoryFromItem_Patch
        {
            public static void Postfix(FishTankFurniture __instance, ref FishTankFurniture.FishTankCategories __result, Item item)
            {
                if (!Config.ModEnabled || __result != FishTankFurniture.FishTankCategories.Swim || __instance.GetAquariumData().ContainsKey(item.ItemId))
                    return;
                __result = FishTankFurniture.FishTankCategories.Decoration;
            }
        }
        [HarmonyPatch(typeof(FishTankFurniture), nameof(FishTankFurniture.UpdateDecorAndFish))]
        public static class FishTankFurniture_UpdateDecorAndFish_Patch
        {
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling FishTankFurniture.UpdateDecorAndFish");

                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is MethodInfo mi && mi == AccessTools.Method(typeof(FishTankFurniture), nameof(FishTankFurniture.GetItemCount)))
                    {
                        codes.Insert(i, new(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(ModEntry.GetItemCountCheck))));
                        i++;
                    }
                }

                return codes.AsEnumerable();
            }
            public static void Postfix(FishTankFurniture __instance)
            {
                if (!Config.ModEnabled)
                    return; 
                skip = true;
                Dictionary<string, List<KeyValuePair<Rectangle, Vector2>>> vd = new();
                for (int j = 0; j < __instance.floorDecorations.Count; j++)
                {
                    if (__instance.floorDecorations[j] != null)
                    {
                        KeyValuePair<Rectangle, Vector2> kvp = __instance.floorDecorations[j].Value;
                        Vector2 pos = kvp.Value;
                        Rectangle rect = kvp.Key;
                        if(vanillaDict.TryGetValue(rect, out var id))
                        {
                            if(!vd.TryGetValue(id, out var list))
                            {
                                list = new();
                                vd[id] = list;
                            }
                            vd[id].Add(kvp);
                        }
                    }
                }
                foreach(var kvp in vd)
                {
                    var items = __instance.heldItems.Where(i => i.ItemId == kvp.Key && i.HasTypeObject()).ToArray();
                    for(int i = 0; i < items.Length; i++)
                    {
                        var item = items[i];
                        if (item.modData.ContainsKey(lockedKey))
                            continue;
                        if (i >= kvp.Value.Count)
                        {
                            item.modData.Remove(dataKey);
                        }
                        else
                        {
                            var kvp2 = kvp.Value[i];
                            var rect = kvp2.Key;
                            var pos = kvp2.Value;
                            item.modData[dataKey] = $"{rect.X},{rect.Y},{rect.Width},{rect.Height}:{pos.X},{pos.Y}";
                        }
                    }
                }

                for (int i = 0; i < __instance.heldItems.Count; i++)
                {
                    var item = __instance.heldItems[i];
                    Dictionary<string, DecorationInfo> dict = null;
                    if (!__instance.CanBeDeposited(item) || DecorationDict.TryGetValue(item.ItemId, out dict))
                    {
                        if (item.modData.ContainsKey(lockedKey))
                            continue;
                        var slot = __instance.floorDecorations.FindIndex(kvp => kvp is null);
                        if(slot > -1)
                        {
                            var slots = __instance.decorationSlots.Where(s => !__instance.floorDecorations.Any(f => f is KeyValuePair<Rectangle, Vector2> kvp && Vector2.Distance(kvp.Value, s) < Config.MinPixelDistance)).ToList();
                            if (slots.Any())
                            {
                                var pos = slots.ElementAt(Game1.random.Next(slots.Count()));
                                var w = 16;
                                var h = 16;
                                string which = "";
                                if (dict is not null)
                                {
                                    which = dict.Keys.ToArray()[Game1.random.Next(dict.Count)];
                                    var data = dict[which];
                                    Rectangle sourceRect;
                                    if(data.SourceRect is null)
                                    {
                                        var texture = SHelper.GameContent.Load<Texture2D>(data.Texture);
                                        sourceRect = new Rectangle(0, 0, texture.Width, texture.Height);
                                    }
                                    else
                                    {
                                        sourceRect = data.SourceRect.Value;
                                    }
                                    w = sourceRect.Width;
                                    h = sourceRect.Height;
                                }
                                AdjustPos(__instance, ref pos, w, h);
                                item.modData[dataKey] = $"{which}|{pos.X},{pos.Y}";
                                __instance.floorDecorations[slot] = new KeyValuePair<Rectangle, Vector2>(new Rectangle(i, 0, 0, 0), pos);
                            }
                        }
                    }
                }
                __instance.floorDecorations.Clear();
                skip = false;
            }
        }

       

        [HarmonyPatch(typeof(FishTankFurniture), nameof(FishTankFurniture.draw), new Type[] { typeof(SpriteBatch), typeof(int), typeof(int), typeof(float) })]
        public static class FishTankFurniture_draw_Patch
        {
            public static void Postfix(FishTankFurniture __instance, SpriteBatch spriteBatch, float alpha)
            {
                if (!Config.ModEnabled || !Furniture.isDrawingLocationFurniture)
                    return;

                var sortRegion = __instance.GetFishSortRegion();
                var bounds = __instance.GetTankBounds();
                var bottomLeft = Game1.GlobalToLocal(new Vector2(bounds.Left, bounds.Bottom - 4));
                var isDown = SHelper.Input.IsDown(Config.ModKey) || SHelper.Input.IsSuppressed(Config.ModKey);
                var mousePos = Game1.getMousePosition();
                int closest = -1;
                float distance = float.MaxValue;
                List<DrawData> drawList = new();
                for (int i = 0; i < __instance.heldItems.Count; i++)
                {
                    var item = __instance.heldItems[i];
                    if (!item.modData.TryGetValue(dataKey, out var str))
                        continue;
                    bool custom = false;
                    var split = str.Split('|');
                    if (split.Length == 2) // custom decor
                    {
                        custom = true;
                    }
                    else
                    {
                        split = str.Split(':');
                        if (split.Length != 2)
                            continue;
                    }
                    var xy = split[1].Split(',');
                    var x = float.Parse(xy[0]);
                    var y = float.Parse(xy[1]);
                    Vector2 pos = bottomLeft + new Vector2(x, -y) * 4;
                    float decoration_layer = Utility.Lerp(sortRegion.Y, sortRegion.X, y / 20f) + x / 10000000f - 1E-06f;
                    DrawData drawData = new()
                    {
                        item = item,
                        pos = pos,
                        rawPos = new(x, y),
                        layer = decoration_layer
                    };
                    Rectangle? cursorRect = null;
                    if (custom)
                    {
                        if (DecorationDict.TryGetValue(item.ItemId, out var dict) && dict.TryGetValue(split[0], out var data))
                        {
                            var texture = SHelper.GameContent.Load<Texture2D>(data.Texture);
                            var sourceRect = data.SourceRect is null ? new Rectangle(0, 0, texture.Width, texture.Height) : data.SourceRect.Value;
                            if (data.Frames > 1)
                            {
                                var offset = Game1.ticks / 60 % data.Frames * sourceRect.Width;
                                sourceRect.X += offset;
                            }
                            drawData.pos += data.DrawOffset;
                            drawData.scale = data.Scale;
                            drawData.source = sourceRect;
                            drawData.texture = texture;
                            cursorRect = new Rectangle((int)drawData.pos.X - sourceRect.Width * 2, (int)(drawData.pos.Y - sourceRect.Height * drawData.scale), (int)(drawData.source.Width * drawData.scale), (int)(drawData.source.Height * drawData.scale));
                        }
                        else
                        {
                            drawData.scale = 4;
                            drawData.source = new(0, 0, 16, 16);
                            drawData.pos -= new Vector2(32, 32);
                            drawData.raw = true;
                            cursorRect = new Rectangle((int)drawData.pos.X, (int)drawData.pos.Y, (int)(drawData.source.Width * drawData.scale), (int)(drawData.source.Height * drawData.scale));
                        }
                    }
                    else
                    {
                        var xywh = split[0].Split(',');
                        drawData.source = new Rectangle(int.Parse(xywh[0]), int.Parse(xywh[1]), int.Parse(xywh[2]), int.Parse(xywh[3]));
                        drawData.texture = __instance.GetAquariumTexture();
                        drawData.scale = 4;
                        cursorRect = new Rectangle((int)(drawData.pos.X - drawData.source.Width * drawData.scale / 2f), (int)(drawData.pos.Y - drawData.source.Height * drawData.scale / 2f), (int)(drawData.source.Width * drawData.scale), (int)(drawData.source.Height * drawData.scale));
                    }

                    if (isDown)
                    {
                        if (cursorRect is not null && cursorRect.Value.Contains(mousePos))
                        {
                            var d = Vector2.Distance(cursorRect.Value.Center.ToVector2(), mousePos.ToVector2());
                            if (d < distance)
                            {
                                distance = d;
                                closest = drawList.Count;
                            }
                        }
                    }
                    drawList.Add(drawData);
                }

                for(int i = 0; i < drawList.Count; i++)
                {
                    var d = drawList[i];
                    var hover = closest == i;
                    if (d.raw)
                    {
                        d.item.drawInMenu(spriteBatch, d.pos, 1f, 1f, d.layer, StackDrawType.Hide, (hover ? Color.Gray : Color.White) * alpha, false);
                        if (isDown && d.item.modData.ContainsKey(lockedKey))
                        {
                            spriteBatch.Draw(SHelper.GameContent.Load<Texture2D>(lockedKey), d.pos, null, Color.White * alpha, 0f, Vector2.Zero, d.scale, SpriteEffects.None, d.layer + 1 / 100000f);
                        }
                    }
                    else
                    {
                        spriteBatch.Draw(d.texture, d.pos, d.source, (hover ? Color.Gray : Color.White) * alpha, 0f, new Vector2(d.source.Width / 2, d.source.Height - 4), d.scale, SpriteEffects.None, d.layer);
                        if (isDown && d.item.modData.ContainsKey(lockedKey))
                        {
                            spriteBatch.Draw(SHelper.GameContent.Load<Texture2D>(lockedKey), d.pos, null, Color.White * alpha, 0f, new Vector2(d.source.Width / 2, d.source.Height - 4), d.scale, SpriteEffects.None, d.layer + 1 / 100000f);
                        }
                    }
                    if(hover)
                    {
                        if (Config.LockKey.JustPressed())
                        {
                            if (d.item.modData.ContainsKey(lockedKey))
                            {
                                d.item.modData.Remove(lockedKey);
                                Game1.playSound("grassyStep");
                            }
                            else
                            {
                                d.item.modData[lockedKey] = "T";
                                Game1.playSound("openBox");
                            }
                        }
                        else if(SHelper.Input.IsDown(Config.LeftKey))
                        {
                            Game1.playSound("grassyStep");
                            ShiftItem(d.item, d.rawPos, -1, 0);
                            SHelper.Input.Suppress(Config.LeftKey);
                        }
                        else if (SHelper.Input.IsDown(Config.RightKey))
                        {
                            Game1.playSound("grassyStep");
                            ShiftItem(d.item, d.rawPos, 1, 0);
                            SHelper.Input.Suppress(Config.RightKey);
                        }
                        else if (SHelper.Input.IsDown(Config.UpKey))
                        {
                            Game1.playSound("grassyStep");
                            ShiftItem(d.item, d.rawPos, 0, 1);
                            SHelper.Input.Suppress(Config.UpKey);
                        }
                        else if (SHelper.Input.IsDown(Config.DownKey))
                        {
                            Game1.playSound("grassyStep");
                            ShiftItem(d.item, d.rawPos, 0, -1);
                            SHelper.Input.Suppress(Config.DownKey);
                        }
                    }
                }
            }

        }
    }
}
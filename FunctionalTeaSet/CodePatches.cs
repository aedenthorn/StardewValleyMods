using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Objects;
using System;
using System.Linq;
using Object = StardewValley.Object;

namespace FunctionalTeaSet
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Furniture), nameof(Furniture.minutesElapsed))]
        public class Furniture_minutesElapsed_Patch
        {
            public static void Postfix(Furniture __instance, int minutes)
            {
                if (!Config.ModEnabled || __instance.heldObject.Value is not Object obj || obj.QualifiedItemId != "(O)341")
                    return;
                obj.minutesElapsed(minutes);
            }
        }
        [HarmonyPatch(typeof(Furniture), nameof(Furniture.DayUpdate))]
        public class Furniture_DayUpdate_Patch
        {
            public static void Postfix(Furniture __instance)
            {
                if (!Config.ModEnabled || __instance.heldObject.Value is not Object obj || obj.QualifiedItemId != "(O)341")
                    return;
                obj.DayUpdate();
            }
        }
        [HarmonyPatch(typeof(Furniture), nameof(Furniture.checkForAction))]
        public class Furniture_checkForAction_Patch
        {
            public static bool Prefix(Furniture __instance, Farmer who, bool justCheckingForActivity, ref bool __result)
            {
                if (!Config.ModEnabled || __instance.heldObject.Value is not Object obj || obj.QualifiedItemId != "(O)341")
                    return true;
                obj.Location = __instance.Location;
                if(obj.checkForAction(who, justCheckingForActivity))
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(Furniture), nameof(Furniture.performObjectDropInAction))]
        public class Furniture_performObjectDropInAction_Patch
        {
            public static bool Prefix(Furniture __instance, Item dropInItem, bool probe, Farmer who, bool returnFalseIfItemConsumed, ref bool __result)
            {
                if (!Config.ModEnabled || __instance.heldObject.Value is not Object obj || obj.QualifiedItemId != "(O)341")
                    return true;
                if(obj.performObjectDropInAction(dropInItem, probe, who, returnFalseIfItemConsumed))
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(Utility), nameof(Utility.isThereAnObjectHereWhichAcceptsThisItem))]
        public class Utility_isThereAnObjectHereWhichAcceptsThisItem_Patch
        {
            public static bool Prefix(GameLocation location, Item item, int x, int y, ref bool __result)
            {
                if (!Config.ModEnabled)
                    return true;
                foreach (Furniture f in location.furniture)
                {
                    if (f.boundingBox.Value.Contains(x, y) && f.heldObject.Value is Object obj && obj.QualifiedItemId == "(O)341")
                    {
                        if(obj.heldObject.Value == null && obj.performObjectDropInAction((Object)item, true, Game1.player, false))
                        {
                            __result = true;
                            return false;
                        }
                    }
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(Furniture), nameof(Furniture.draw), new Type[] { typeof(SpriteBatch), typeof(int), typeof(int), typeof(float) })]
        public class Furniture_draw_Patch
        {
            public static void Postfix(Furniture __instance, SpriteBatch spriteBatch, int x, int y)
            {

                if(!Config.ModEnabled || __instance.heldObject.Value is not Object obj || obj.QualifiedItemId != "(O)341" || obj.heldObject.Value is null)
                    return;
                if (obj.readyForHarvest.Value)
                {
                    float base_sort = (__instance.boundingBox.Value.Bottom + 2) / 10000f;

                    float yOffset = 4f * (float)Math.Round(Math.Sin(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 250.0), 2);
                    var pos = Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(__instance.boundingBox.Center.X - 40), (float)(__instance.boundingBox.Center.Y - 88 - (__instance.drawHeldObjectLow.Value ? 32 : 85) + yOffset)));
                    spriteBatch.Draw(Game1.mouseCursors, pos, new Microsoft.Xna.Framework.Rectangle?(new Microsoft.Xna.Framework.Rectangle(141, 465, 20, 24)), Color.White * 0.75f, 0f, Vector2.Zero, 4f, SpriteEffects.None, base_sort + 1E-06f);
                    ParsedItemData heldItemData2 = ItemRegistry.GetDataOrErrorItem(obj.heldObject.Value.QualifiedItemId);
                    Texture2D texture3 = heldItemData2.GetTexture();
                    ColoredObject coloredObj = obj.heldObject.Value as ColoredObject;
                    if (coloredObj != null)
                    {
                        coloredObj.drawInMenu(spriteBatch, pos, 1f, 0.75f, base_sort + 1.1E-05f);
                        return;
                    }
                    spriteBatch.Draw(texture3, pos + new Vector2(38, 36), new Microsoft.Xna.Framework.Rectangle?(heldItemData2.GetSourceRect(0, null)), Color.White * 0.75f, 0f, new Vector2(8f, 8f), 4f, SpriteEffects.None, base_sort + 1E-05f);
                    if (obj.heldObject.Value.Stack > 1)
                    {
                        obj.heldObject.Value.DrawMenuIcons(spriteBatch, pos + new Vector2(4, 4), 1f, 1f, base_sort + 1.2E-05f, StackDrawType.Draw, Color.White);
                        return;
                    }
                    if (obj.heldObject.Value.Quality > 0)
                    {
                        obj.heldObject.Value.DrawMenuIcons(spriteBatch, pos + new Vector2(4, 4), 1f, 1f, base_sort + 1.2E-05f, StackDrawType.HideButShowQuality, Color.White);
                    }
                }
                else if (Config.ShowSteam && Game1.random.NextDouble() >= 0.9)
                {
                    var pos = new Vector2((float)(__instance.boundingBox.Center.X), (float)(__instance.boundingBox.Center.Y - (__instance.drawHeldObjectLow.Value ? 32 : 85)));
                    TemporaryAnimatedSprite sprite = TemporaryAnimatedSprite.GetTemporaryAnimatedSprite("LooseSprites\\Cursors", new Rectangle(372, 1956, 10, 10), pos + new Vector2(0, 0), false, 0.002f, Color.White);
                    sprite.alpha = 0.5f;
                    sprite.motion = new Vector2(0f, -0.5f);
                    sprite.acceleration = new Vector2(0.002f, 0f);
                    sprite.interval = 99999f;
                    sprite.layerDepth = 1f;
                    sprite.scale = 1;
                    sprite.scaleChange = 0.02f;
                    sprite.rotationChange = (float)Game1.random.Next(-5, 6) * 3.1415927f / 256f;
                    __instance.Location.temporarySprites.Add(sprite);
                }
            }
        }
        [HarmonyPatch(typeof(GameStateQuery), "CheckConditionsImpl")]
        public class GameStateQuery_CheckConditionsImpl_Patch
        {
            public static bool Prefix(string queryString, ref bool __result)
            {
                if (!Config.ModEnabled)
                    return true;
                if(queryString == espressoCondition)
                {
                    __result = SHelper.Input.IsDown(Config.TripleShotEspressoModKey);
                    return false;
                }
                if (queryString == stardropCondition)
                {
                    if (SHelper.Input.IsDown(Config.StardropTeaModKey))
                    {
                        if(Game1.player.Items.ContainsId(Config.StardropTeaAdditive))
                        {
                            var index = Game1.player.Items.ToList().FindIndex(i => i.QualifiedItemId == Config.StardropTeaAdditive);
                            Game1.player.Items[index] = Game1.player.Items[index].ConsumeStack(1);
                            Game1.playSound("breathin", null);
                            __result = true;
                        }
                        else
                        {
                            __result = false;
                        }
                    }
                    return false;
                }
                return true;
            }
        }
    }
}
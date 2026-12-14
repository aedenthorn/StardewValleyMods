using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.GameData.Crafting;
using StardewValley.Menus;
using System;

namespace TailorMenuTweaks
{
    public partial class ModEntry
    {
        public static PerScreen<TailorItemRecipe> currentRecipe = new();
        public static PerScreen<bool> female = new(() => true);
        public static PerScreen<bool> multiple = new(() => false);

        [HarmonyPatch(typeof(TailoringMenu), new Type[] { })]
        [HarmonyPatch(MethodType.Constructor)]
        public class TailoringMenu_Patch
        {
            public static void Prefix(TailoringMenu __instance)
            {
                female.Value = !Game1.player.IsMale;
                currentRecipe.Value = null;
                multiple.Value = false;
            }
        }
        [HarmonyPatch(typeof(TailoringMenu), "_ValidateCraft")]
        public class TailoringMenu_ValidateCraft_Patch
        {
            public static void Postfix(TailoringMenu __instance, bool ____isMultipleResultCraft)
            {
                Item left_item = __instance.leftIngredientSpot.item;
                Item right_item = __instance.rightIngredientSpot.item;
                currentRecipe.Value = null;
                multiple.Value = __instance.GetRecipeForItems(left_item, right_item) is TailorItemRecipe recipe && (recipe.CraftedItemIds?.Count > 1 || recipe.CraftedItemIdFeminine != null);
            }
        }
        [HarmonyPatch(typeof(TailoringMenu), nameof(TailoringMenu.CraftItem))]
        public class TailoringMenu_CraftItem_Patch
        {
            public static bool Prefix(TailoringMenu __instance, ref Item __result)
            {
                if (!Config.ModEnabled || !Config.PickCurrentResult || (multiple.Value && !Config.ShowMultipleResults) || currentRecipe.Value is null || __instance.craftResultDisplay?.item is not Item item)
                    return true;
                __result = item;
                return false;
            }
        }
        [HarmonyPatch(typeof(TailoringMenu), nameof(TailoringMenu.receiveLeftClick))]
        public class TailoringMenu_receiveLeftClick_Patch
        {
            public static bool Prefix(TailoringMenu __instance, int x, int y, ref int ____timeUntilCraft, ref ICue ____sewingSound)
            {
                if(!Config.ModEnabled)
                    return true;
                if (Config.ShowGenderSwitch && currentRecipe.Value is TailorItemRecipe recipe && recipe.CraftedItemIdFeminine is not null)
                {
                    var drawPos = new Vector2(__instance.xPositionOnScreen + 32, __instance.yPositionOnScreen + 96);
                    if (x >= drawPos.X && x <= drawPos.X + 24 * 2 &&
                       y >= drawPos.Y && y <= drawPos.Y + 24 * 2)
                    {
                        female.Value = !female.Value;
                        currentRecipe.Value = null;
                        Game1.playSound("stoneStep", null);
                        return false;
                    }
                }
                if (__instance.craftResultDisplay.containsPoint(x, y))
                {
                    if (__instance.heldItem == null)
                    {
                        bool fail = false;
                        if (!__instance.CanFitCraftedItem())
                        {
                            Game1.playSound("cancel", null);
                            Game1.showRedMessage(Game1.content.LoadString("Strings\\StringsFromCSFiles:Crop.cs.588"), true);
                            ____timeUntilCraft = 0;
                            fail = true;
                        }
                        if (!fail && __instance.IsValidCraft(__instance.leftIngredientSpot.item, __instance.rightIngredientSpot.item))
                        {
                            Game1.playSound("bigSelect", null);
                            Game1.playSound("sewing_loop", out ____sewingSound);
                            __instance.startTailoringButton.scale = __instance.startTailoringButton.baseScale;
                            ____timeUntilCraft = 1500;
                            AccessTools.Method(typeof(TailoringMenu), "_UpdateDescriptionText").Invoke(__instance, null);
                        }
                        else
                        {
                            Game1.playSound("sell", null);
                        }
                    }
                    else
                    {
                        Game1.playSound("sell", null);
                    }
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(TailoringMenu), nameof(TailoringMenu.draw))]
        public class TailoringMenu_draw_Patch
        {
            public static void Prefix(TailoringMenu __instance, SpriteBatch b, bool ____isDyeCraft, ref bool ____isMultipleResultCraft)
            {
                if (!Config.ModEnabled || ____isDyeCraft || __instance.IsBusy() || __instance.craftResultDisplay.item is null)
                    return;
                if (Config.ShowMultipleResults && multiple.Value)
                {
                    if(currentRecipe.Value is null || Game1.currentGameTime.TotalGameTime.Ticks % Config.MultipleResultsRate == 0)
                    {
                        if(currentRecipe.Value is null)
                        {
                            Item left_item = __instance.leftIngredientSpot.item;
                            Item right_item = __instance.rightIngredientSpot.item;
                            currentRecipe.Value = __instance.GetRecipeForItems(left_item, right_item);

                        }
                        string id = currentRecipe.Value.CraftedItemId;
                        if (currentRecipe.Value.CraftedItemIds?.Count > 1)
                        {
                            id = currentRecipe.Value.CraftedItemIds[(int)(Game1.currentGameTime.TotalGameTime.Ticks / Config.MultipleResultsRate % currentRecipe.Value.CraftedItemIds.Count)];
                        }
                        else if (currentRecipe.Value.CraftedItemIdFeminine != null)
                        {
                            if (Config.ShowGenderSwitch && female.Value)
                            {
                                id = currentRecipe.Value.CraftedItemIdFeminine;
                            }
                        }
                        id = TailoringMenu.ConvertLegacyItemId(id);
                        Item item = ItemRegistry.Create(id, 1, 0, false);
                        if(Game1.player.HasTailoredThisItem(item))
                        {
                            __instance.craftResultDisplay.item = item;
                        }
                    }
                    ____isMultipleResultCraft = false;
                }
            }
            public static void Postfix(TailoringMenu __instance, SpriteBatch b)
            {
                if (!Config.ModEnabled || !Config.ShowGenderSwitch || currentRecipe.Value is not TailorItemRecipe recipe || recipe.CraftedItemIdFeminine is null)
                    return;
                var tex = SHelper.ModContent.Load<Texture2D>("assets/fm.png");
                var drawPos = new Vector2(__instance.xPositionOnScreen + 32, __instance.yPositionOnScreen + 96);
                b.Draw(tex, drawPos, new Rectangle(female.Value ? 0 : 24, 0, 24, 24), Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 1f);
                __instance.drawMouse(b);
                var pos = Game1.getMousePosition(true);
                if (pos.X >= drawPos.X && pos.X <= drawPos.X + 24 * 2 &&
                   pos.Y >= drawPos.Y && pos.Y <= drawPos.Y + 24 * 2)
                {
                    IClickableMenu.drawHoverText(b, SHelper.Translation.Get("gender"), Game1.smallFont);
                }
            }
        }
        [HarmonyPatch(typeof(Farmer), nameof(Farmer.HasTailoredThisItem))]
        public class Farmer_HasTailoredThisItem_Patch
        {
            public static bool Prefix(ref bool __result)
            {
                if (!Config.ModEnabled || !Config.ShowUntailoredResults)
                    return true;
                __result = true;
                return false;
            }
        }
    }
}
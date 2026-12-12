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
        [HarmonyPatch(typeof(TailoringMenu), new Type[] { })]
        [HarmonyPatch(MethodType.Constructor)]
        public class TailoringMenu_Patch
        {
            public static void Prefix(TailoringMenu __instance, SpriteBatch b)
            {
                female.Value = !Game1.player.IsMale;
            }
        }
        [HarmonyPatch(typeof(TailoringMenu), "_CreateButtons")]
        public class TailoringMenu_CreateButtons_Patch
        {
            public static void Postfix(TailoringMenu __instance, SpriteBatch b)
            {
                Item left_item = __instance.leftIngredientSpot.item;
                Item right_item = __instance.rightIngredientSpot.item;
                currentRecipe.Value = __instance.GetRecipeForItems(left_item, right_item);
            }
        }
        [HarmonyPatch(typeof(TailoringMenu), nameof(TailoringMenu.draw))]
        public class TailoringMenu_draw_Patch
        {
            public static void Prefix(TailoringMenu __instance, SpriteBatch b, bool ____isDyeCraft, ref bool ____isMultipleResultCraft)
            {
                if (!Config.ModEnabled || ____isDyeCraft || __instance.craftResultDisplay.item is null)
                    return;
                if (Config.ShowMultipleResults && ____isMultipleResultCraft)
                {
                    ____isMultipleResultCraft = false;
                    if(Game1.currentGameTime.TotalGameTime.Ticks % Config.MultipleResultsRate == 0)
                    {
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
                }
            }
            public static void Postfix(TailoringMenu __instance, SpriteBatch b)
            {
                if (!Config.ModEnabled || !Config.ShowGenderSwitch)
                    return;
                var tex = SHelper.ModContent.Load<Texture2D>("assets/fm.png");
                b.Draw(tex, new Vector2(__instance.xPositionOnScreen + 16, __instance.yPositionOnScreen + 16), new Rectangle(0, female.Value ? 0 : 24, 24, 24), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);
                __instance.drawMouse(b);
            }
        }
        [HarmonyPatch(typeof(Farmer), nameof(Farmer.HasTailoredThisItem))]
        public class Farmer_HasTailoredThisItem_Patch
        {
            public static bool Prefix(Farmer __instance, ref bool __result)
            {
                if (!Config.ModEnabled || !Config.ShowUntailoredResults)
                    return true;
                __result = true;
                return false;
            }
        }
    }
}
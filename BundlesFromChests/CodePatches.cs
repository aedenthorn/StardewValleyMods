using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Inventories;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace BundlesFromChests
{
    public partial class ModEntry
    {

        [HarmonyPatch(typeof(InventoryMenu), nameof(InventoryMenu.draw), new Type[] { typeof(SpriteBatch)})]
        public class InventoryMenu_draw_Patch
        {
            public static void Prefix(InventoryMenu __instance, SpriteBatch b)
            {
                if (!Config.ModEnabled || Game1.activeClickableMenu is not JunimoNoteMenu menu)
                    return;
                if (__instance.capacity > 36)
                {
                    b.Draw(menu.noteTexture, new Vector2((float)menu.xPositionOnScreen - ((int)Math.Ceiling(__instance.capacity / 6f) - 6) * 72 - 8, (float)menu.yPositionOnScreen), new Rectangle?(new Rectangle(320, 0, 140, 180)), Color.White, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0.1f);

                    if (menu.backButton != null)
                    {
                        menu.backButton.draw(b);
                    }
                }
            }
            public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                SMonitor.Log($"Transpiling InventoryMenu.draw");
                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (i < codes.Count - 4 && codes[i].operand is FieldInfo fi && fi == AccessTools.Method(typeof(InventoryMenu), nameof(InventoryMenu.capacity)) && codes[i + 2].opcode == OpCodes.Div && codes[i + 1].operand is FieldInfo fi2 && fi2 == AccessTools.Method(typeof(InventoryMenu), nameof(InventoryMenu.rows)))
                    {
                        SMonitor.Log($"adding method to fix cols");
                        codes.Insert(i + 3, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(FixCols))));
                        codes.Insert(i + 3, new CodeInstruction(OpCodes.Ldarg_0));
                        i += 4;
                    }
                }

                return codes.AsEnumerable();
            }
        }
        [HarmonyPatch(typeof(InventoryMenu), new Type[] { typeof(int), typeof(int), typeof(bool), typeof(IList<Item>), typeof(InventoryMenu.highlightThisItem), typeof(int), typeof(int), typeof(int), typeof(int), typeof(bool) })]
        [HarmonyPatch(MethodType.Constructor)]
        public static class InventoryMenu_Patch
        {
            public static void Postfix(InventoryMenu __instance)
            {
                if (Game1.activeClickableMenu is JunimoNoteMenu && __instance.capacity % __instance.rows != 0)
                {
                    for (int i = 0; i < __instance.inventory.Count; i++)
                    {
                        int cols = (int)Math.Ceiling(__instance.capacity / (float)__instance.rows);
                        int x = __instance.xPositionOnScreen + i % cols * 64 + 8 * (i % cols);
                        int y = __instance.yPositionOnScreen + i / cols * (64 + 8) + (i / cols - 1) * 4;
                        __instance.inventory[i].bounds.X = x;
                        __instance.inventory[i].bounds.Y = y;
                    }
                }
            }
        }
        public static IEnumerable<CodeInstruction> InventoryMenu_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = new List<CodeInstruction>(instructions);
            for (int i = 0; i < codes.Count; i++)
            {
                if (i < codes.Count - 4 && codes[i].operand is FieldInfo fi && fi == AccessTools.Field(typeof(InventoryMenu), nameof(InventoryMenu.capacity))  && codes[i + 3].opcode == OpCodes.Div && codes[i + 2].operand is FieldInfo fi2 && fi2 == AccessTools.Field(typeof(InventoryMenu), nameof(InventoryMenu.rows))) 
                { 
                    SMonitor.Log($"adding method to fix cols");
                    codes.Insert(i + 4, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(ModEntry), nameof(FixCols))));
                    codes.Insert(i + 4, new CodeInstruction(OpCodes.Ldarg_0));
                    i += 7;
                }
            }

            return codes.AsEnumerable();
        }
        [HarmonyPatch(typeof(JunimoNoteMenu), nameof(JunimoNoteMenu.setUpMenu))]
        public static class JunimoNoteMenu_setUpMenu_Patch
        {
            public static void Prefix(JunimoNoteMenu __instance)
            {
                currentDropDown.Value = null;
            }
        }

        [HarmonyPatch(typeof(JunimoNoteMenu), nameof(JunimoNoteMenu.receiveLeftClick))]
        public class JunimoNoteMenu_receiveLeftClick_Patch
        {
            public static bool Prefix(JunimoNoteMenu __instance, int x, int y, bool playSound)
            {
                if (!Config.ModEnabled || !__instance.specificBundlePage)
                    return true;
                if (!__instance.isWithinBounds(x, y) && __instance.inventory.isWithinBounds(x, y))
                {
                    if (!__instance.currentPageBundle.complete && __instance.currentPageBundle.completionTimer <= 0)
                    {
                        __instance.heldItem = __instance.inventory.leftClick(x, y, __instance.heldItem, true);
                    }
                    return false;
                }
                if (currentDropDown.Value is DropDown dd && dd.bounds.Contains(x, y))
                {
                    dd.receiveLeftClick(x, y);
                    return false;
                }
                //for (int i = 0; i < __instance.ingredientSlots.Count; i++)
                //{
                //    if (__instance.heldItem is null && __instance.ingredientSlots[i].item is Item item)
                //    {
                //        __instance.heldItem = item;
                //        __instance.ingredientSlots[i].item = null;
                //        var ing = __instance.currentPageBundle.ingredients[i];
                //        ing.completed = false;
                //        __instance.currentPageBundle.ingredients[i] = ing;
                //        CommunityCenter communityCenter = Game1.RequireLocation<CommunityCenter>("CommunityCenter", false);
                //        communityCenter.bundles.FieldDict[__instance.currentPageBundle.bundleIndex][i] = false;
                //    }
                //}
                return true;
            }
        }
        [HarmonyPatch(typeof(IClickableMenu), nameof(IClickableMenu.leftClickHeld))]
        public class IClickableMenu_leftClickHeld_Patch
        {
            public static bool Prefix(IClickableMenu __instance, int x, int y)
            {
                if(Config.ModEnabled && __instance is JunimoNoteMenu menu && menu.specificBundlePage && currentDropDown.Value is DropDown dd && dd.clicked)
                {
                    dd.leftClickHeld(x, y);
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(IClickableMenu), nameof(IClickableMenu.receiveScrollWheelAction))]
        public class IClickableMenu_receiveScrollWheelAction_Patch
        {
            public static bool Prefix(IClickableMenu __instance, int direction)
            {
                if(Config.ModEnabled && __instance is JunimoNoteMenu menu && menu.specificBundlePage && currentDropDown.Value is DropDown dd && dd.bounds.Contains(Game1.getMouseX(true), Game1.getMouseY(true)))
                {
                    dd.ChangeSelected(-Math.Sign(direction));
                    SetCurrentInventory(menu, dd.GetCurrentItem());
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(JunimoNoteMenu), nameof(JunimoNoteMenu.receiveKeyPress))]
        public class JunimoNoteMenu_receiveKeyPress_Patch
        {
            public static bool Prefix(JunimoNoteMenu __instance, Keys key)
            {
                if (!Config.ModEnabled)
                    return true;
                if (__instance.specificBundlePage && currentDropDown.Value is DropDown dd && ((Keys)Config.PrevButton == key || (Keys)Config.NextButton == key))
                {
                    dd.ChangeSelected(((Keys)Config.NextButton == key) ? 1 : -1);
                    SetCurrentInventory(__instance, dd.GetCurrentItem());
                    return false;
                }
                if(!__instance.specificBundlePage && ((Keys)Config.PrevButton == key || (Keys)Config.NextButton == key))
                {
                    __instance.SwapPage((Keys)Config.PrevButton == key ? -1 : 1);
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(IClickableMenu), nameof(IClickableMenu.releaseLeftClick))]
        public class IClickableMenu_releaseLeftClick_Patch
        {
            public static bool Prefix(IClickableMenu __instance, int x, int y)
            {
                if(Config.ModEnabled && __instance is JunimoNoteMenu menu && menu.specificBundlePage && currentDropDown.Value is DropDown dd && dd.clicked)
                {
                    dd.leftClickReleased(x, y);
                    SetCurrentInventory(menu, dd.GetCurrentItem());
                    return false;
                }
                return true;
            }

        }
        [HarmonyPatch(typeof(JunimoNoteMenu), nameof(JunimoNoteMenu.draw), new Type[] { typeof(SpriteBatch) })]
        public class JunimoNoteMenu_draw_Patch
        {
            public static void Postfix(JunimoNoteMenu __instance, SpriteBatch b)
            {
                if (!Config.ModEnabled || !__instance.specificBundlePage)
                {
                    currentDropDown.Value = null;
                    return;
                }

                var im = __instance.inventory;
                if (currentDropDown.Value is null)
                {
                    var names = Game1.locations.SelectMany(l => l.Objects.Values.Where(o => o is Chest c && c.playerChest.Value && c.CanBeGrabbed && !c.modData.ContainsKey("aedenthorn.AdvancedLootFramework/IsAdvancedLootFrameworkChest")).Select(o => new KeyValuePair<Inventory, string>((o as Chest).Items, GetName(o)))).ToList();
                    names.Sort((KeyValuePair<Inventory, string> a, KeyValuePair<Inventory, string> b) =>
                    {
                        return a.Value.CompareTo(b.Value);
                    });
                    names.Insert(0, new(Game1.player.Items, SHelper.Translation.Get("player-inventory")));
                    currentDropDown.Value = new(names, __instance);
                    if(__instance.inventory.actualInventory != Game1.player.Items && __instance.inventory.actualInventory is Inventory inv)
                    {
                        currentDropDown.Value.SetCurrentItem(inv);
                    }
                }
                currentDropDown.Value.draw(b, 0, 0);
                __instance.drawMouse(b);
            }
        }
    }
}
using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;
using System;
using System.Collections.Generic;

namespace CompareWithEquipped
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(InventoryMenu), nameof(InventoryMenu.draw), new Type[] { typeof(SpriteBatch) })]
        public class InventoryMenu_draw_Patch
        {
            public static void Postfix(InventoryMenu __instance)
            {

                if(!Config.ModEnabled)
                    return;
                if(currentInventoryMenus.Value == null)
                {
                    currentInventoryMenus.Value = new List<InventoryMenu>();
                }
                if(!currentInventoryMenus.Value.Contains(__instance))
                {
                    currentInventoryMenus.Value.Add(__instance);
                }
            }
        }
        [HarmonyPatch(typeof(GameMenu), nameof(GameMenu.changeTab))]
        public class GameMenu_changeTab_Patch
        {
            public static void Postfix()
            {
                currentInventoryMenus.Value = null;
            }
        }
        [HarmonyPatch(typeof(InventoryMenu), nameof(InventoryMenu.GetBorder))]
        public class InventoryMenu_GetBorder_Patch
        {
            public static void Postfix(InventoryMenu __instance)
            {

                if(!Config.ModEnabled)
                    return;
                if(currentInventoryMenus.Value == null)
                {
                    currentInventoryMenus.Value = new List<InventoryMenu>();
                }
                if(!currentInventoryMenus.Value.Contains(__instance))
                {
                    currentInventoryMenus.Value.Add(__instance);
                }
            }
        }
        [HarmonyPatch(typeof(InventoryMenu), nameof(InventoryMenu.rightClick))]
        public class InventoryMenu_rightClick_Patch
        {
            public static bool Prefix(InventoryMenu __instance, int x, int y)
            {
                if (!Config.ModEnabled || (Config.ModKey != SButton.None && !SHelper.Input.IsDown(Config.ModKey)) || __instance.hover(x, y, null) is not Item hoverItem)
                    return true;
                var pos = __instance.getInventoryPositionOfClick(x, y);
                if (pos == -1)
                    return true;
                if (!TrySwapEquipment(hoverItem, out Item equipped))
                    return true;
                if(__instance.actualInventory == Game1.player.Items)
                {
                    __instance.actualInventory[pos] = equipped;
                }
                else
                {
                    __instance.actualInventory[pos] = null;
                    if (equipped != null && !Game1.player.addItemToInventoryBool(equipped))
                    {
                        Game1.createItemDebris(equipped, Game1.player.getStandingPosition(), 1, null, -1, false);
                    }
                }
                return false;
            }

            
        }
        [HarmonyPatch(typeof(Toolbar), nameof(Toolbar.receiveRightClick))]
        public class Toolbar_receiveRightClick_Patch
        {
            public static bool Prefix(Toolbar __instance, int x, int y)
            {
                if (!Config.ModEnabled || (Config.ModKey != SButton.None && !SHelper.Input.IsDown(Config.ModKey)))
                    return true;
                foreach (ClickableComponent c in __instance.buttons)
                {
                    if (c.containsPoint(x, y))
                    {
                        int slotNumber = Convert.ToInt32(c.name);
                        if (slotNumber < Game1.player.Items.Count && Game1.player.Items[slotNumber] is Item hoverItem)
                        {
                            if (!TrySwapEquipment(hoverItem, out Item equipped))
                                return true;
                            Game1.player.Items[slotNumber] = equipped;
                            return false;
                        }
                    }
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(InventoryPage), nameof(InventoryPage.receiveRightClick))]
        public class InventoryPage_receiveRightClick_Patch
        {
            public static bool Prefix(InventoryPage __instance, int x, int y)
            {
                if (!Config.ModEnabled || (Config.ModKey != SButton.None && !SHelper.Input.IsDown(Config.ModKey)))
                    return true;
                Item item = null;
                foreach (ClickableComponent c in __instance.equipmentIcons)
                {
                    if (c.containsPoint(x, y))
                    {
                        string name = c.name;
                        switch (name)
                        {
                            case "Hat":
                                if (Game1.player.hat.Value is Hat hat)
                                {
                                    item = hat;
                                    Game1.player.hat.Value = null;
                                }
                                break;
                            case "Shirt":
                                if (Game1.player.shirtItem.Value is Clothing shirt)
                                {
                                    item = shirt;
                                    Game1.player.shirtItem.Value = null;
                                }
                                break;
                            case "Pants":
                                if (Game1.player.pantsItem.Value is Clothing pants)
                                {
                                    item = pants;
                                    Game1.player.pantsItem.Value = null;
                                }
                                break;
                            case "Boots":
                                if (Game1.player.boots.Value is Boots boots)
                                {
                                    item = boots;
                                    Game1.player.boots.Value = null;
                                }
                                break;
                            case "Left Ring":
                                if (Game1.player.leftRing.Value is Ring left)
                                {
                                    item = left;
                                    Game1.player.leftRing.Value = null;
                                }
                                break;
                            case "Right Ring":
                                if (Game1.player.rightRing.Value is Ring right)
                                {
                                    item = right;
                                    Game1.player.rightRing.Value = null;
                                }
                                break;
                            //case "Trinket":
                            //    int trinket_index = c.myID - 120;
                            //    if (Game1.player.trinketItems.Count > trinket_index)
                            //    {
                            //        item = Game1.player.trinketItems[trinket_index];
                            //        Game1.player.trinketItems[trinket_index] = null;
                            //    }
                            //    break;
                        }
                    }
                }                   
                if(item is not null)
                {
                    Game1.playSound("dwop", null);

                    if (!Game1.player.addItemToInventoryBool(item))
                    {
                        Game1.createItemDebris(item, Game1.player.getStandingPosition(), 1, null, -1, false);
                    }
                    return false;
                }
                return true;
            }
        }
    }
}
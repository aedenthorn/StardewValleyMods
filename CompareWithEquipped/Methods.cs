using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.Objects.Trinkets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace CompareWithEquipped
{
    public partial class ModEntry
    {
        private static bool TrySwapEquipment(Item hoverItem, out Item equipped)
        {
            Item item = Utility.PerformSpecialItemPlaceReplacement(hoverItem);
            equipped = null;
            if (item is Hat hat)
            {
                Game1.playSound("grassyStep", null);
                equipped = Game1.player.Equip<Hat>(hat, Game1.player.hat);
            }
            else if (item is Boots boots)
            {
                Game1.playSound("sandyStep", null);
                DelayedAction.playSoundAfterDelay("sandyStep", 150, null, null, -1, false);
                equipped = Game1.player.Equip<Boots>(boots, Game1.player.boots);
            }
            else if (item is Clothing c)
            {
                if (c.clothesType.Value == Clothing.ClothesType.SHIRT)
                {
                    Game1.playSound("sandyStep", null);
                    equipped = Game1.player.Equip<Clothing>(c, Game1.player.shirtItem);
                }
                else if (c.clothesType.Value == Clothing.ClothesType.PANTS)
                {
                    Game1.playSound("sandyStep", null);
                    equipped = Game1.player.Equip<Clothing>(c, Game1.player.pantsItem);
                }
            }
            else if (item is Ring ring)
            {
                Game1.playSound("crit", null);
                var left = Game1.player.leftRing.Value;
                var right = Game1.player.rightRing.Value;
                if (SHelper.Input.IsDown(Config.AltKey))
                {
                    if (right is null)
                    {
                        equipped = Game1.player.Equip<Ring>(ring, Game1.player.rightRing);
                    }

                    else if (left is null)
                    {
                        equipped = Game1.player.Equip<Ring>(ring, Game1.player.leftRing);
                    }
                    else
                    {
                        equipped = Game1.player.Equip<Ring>(ring, Game1.player.rightRing);
                    }
                }
                else
                {
                    if (left is null)
                    {
                        equipped = Game1.player.Equip<Ring>(ring, Game1.player.leftRing);
                    }
                    else if (right is null)
                    {
                        equipped = Game1.player.Equip<Ring>(ring, Game1.player.rightRing);
                    }
                    else
                    {
                        equipped = Game1.player.Equip<Ring>(ring, Game1.player.leftRing);
                    }
                }
            }
            //else if (item is Trinket trinket)
            //{
            //    Game1.playSound("clank", null);
            //    if(Game1.player.trinketItems.Count > 0)
            //    {
            //        equipped = Game1.player.trinketItems[0];
            //        Game1.player.trinketItems[0] = trinket;
            //    }
            //    else
            //    {
            //        Game1.player.trinketItems.Add(trinket);
            //    }
            //}
            else
            {
                return false;
            }
            equipped = Utility.PerformSpecialItemGrabReplacement(equipped);

            return true;
        }
    }
}
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;
using System;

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
        public static void DrawItems(Item item, SpriteBatch spriteBatch)
        {
            Item equipped = null;
            Item equipped2 = null;
            if (item is Hat)
            {
                equipped = Game1.player.hat.Value;

            }
            else if (item is Boots)
            {
                equipped = Game1.player.boots.Value;
            }
            else if (item is Clothing c && Config.ShowForClothes)
            {
                if (c.clothesType.Value == Clothing.ClothesType.SHIRT)
                {
                    equipped = Game1.player.shirtItem.Value;
                }
                else if (c.clothesType.Value == Clothing.ClothesType.PANTS)
                {
                    equipped = Game1.player.pantsItem.Value;
                }
            }
            else if (item is Ring)
            {
                equipped = Game1.player.leftRing.Value;
                equipped2 = Game1.player.rightRing.Value;
            }
            //else if (item is Trinket)
            //{
            //    equipped = Game1.player.trinketItems.Count == 1 ? Game1.player.trinketItems[0] : null;
            //}
            if (equipped == item)
            {
                return;
            }
            int x = Game1.getMouseX(true);
            int width = GetWidth(item);
            int width2 = width + (equipped is not null ? GetWidth(equipped) : 0);
            if (equipped2 != null)
            {
                var hoverTitle = equipped2.DisplayName;
                var hoverText = equipped2.getDescription();
                IClickableMenu.drawHoverText(spriteBatch, hoverText, Game1.smallFont, width2, 0, -1, hoverTitle, -1, null, equipped2, -1, null, -1, -1, -1, 1f, null, null, null, null, null, null, 1f, -1, -1);
            }
            if (equipped != null)
            {
                var hoverTitle = equipped.DisplayName;
                var hoverText = equipped.getDescription();
                //e.SpriteBatch.DrawString(Game1.dialogueFont, width.ToString(), Vector2.Zero, Color.White);
                IClickableMenu.drawHoverText(spriteBatch, hoverText, Game1.smallFont, width, 0, -1, hoverTitle, -1, null, equipped, -1, null, -1, -1, -1, 1f, null, null, null, null, null, null, 1f, -1, -1);
            }
        }

        public static int GetWidth(Item item)
        {
            var desc = item.getDescription();
            var name = item.DisplayName;
            var width = (int)Math.Ceiling(Math.Max((int)Game1.smallFont.MeasureString(desc).X, Game1.dialogueFont.MeasureString(name).X)) + 32;
            var cat = item.getCategoryName();
            if (cat.Length > 0)
            {
                width = Math.Max(width, (int)Game1.smallFont.MeasureString(cat).X + 32);
            }
            IClickableMenu.HoverTextStringBuilder.Clear();
            IClickableMenu.HoverTextStringBuilder.Append(desc);
            int buffer = 92;
            Point p = item.getExtraSpaceNeededForTooltipSpecialIcons(Game1.smallFont, width, buffer, 200, IClickableMenu.HoverTextStringBuilder, name, -1);
            width = ((p.X != 0) ? p.X : width);
            return width;
        }

    }
}
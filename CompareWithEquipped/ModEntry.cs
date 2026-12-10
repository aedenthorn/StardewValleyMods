using CustomSeasoning;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValley.Objects.Trinkets;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using xTile.Dimensions;
using static System.Net.Mime.MediaTypeNames;

namespace CompareWithEquipped
{
    /// <summary>The mod entry point.</summary>
    public partial class ModEntry : Mod
    {

        public static IMonitor SMonitor;
        public static IModHelper SHelper;
        public static ModConfig Config;

        public static ModEntry context;
        public static PerScreen<List<InventoryMenu>> currentInventoryMenus = new PerScreen<List<InventoryMenu>>(() => null);


        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            Config = Helper.ReadConfig<ModConfig>();

            if (!Config.ModEnabled)
                return;

            context = this;

            SMonitor = Monitor;
            SHelper = helper;

            helper.Events.GameLoop.GameLaunched += GameLoop_GameLaunched;
            helper.Events.Display.RenderedActiveMenu += Display_RenderedActiveMenu;
            helper.Events.Display.MenuChanged += Display_MenuChanged;

            var harmony = new Harmony(ModManifest.UniqueID);
            harmony.PatchAll();

        }

        private void Display_MenuChanged(object sender, MenuChangedEventArgs e)
        {
            if(Game1.activeClickableMenu is null)
                currentInventoryMenus.Value = null;
        }

        private void Display_RenderedActiveMenu(object sender, RenderedActiveMenuEventArgs e)
        {
            if (!Config.ModEnabled || (Config.ModKey != SButton.None && !SHelper.Input.IsDown(Config.ModKey)))
                return;

            Item item = null;
            int x = Game1.getMouseX(), y = Game1.getMouseY();
            if(currentInventoryMenus.Value is not null)
            {
                foreach (var im in currentInventoryMenus.Value)
                {
                    if (im.hover(x, y, null) is Item i)
                    {
                        item = i;
                        break;
                    }
                }
            }
            if (item is null)
            {
                foreach (var menu in Game1.onScreenMenus)
                {
                    if (menu is Toolbar toolbar)
                    {
                        foreach (ClickableComponent c in toolbar.buttons)
                        {
                            if (c.containsPoint(x, y))
                            {
                                int slotNumber = Convert.ToInt32(c.name);
                                if (slotNumber < Game1.player.Items.Count && Game1.player.Items[slotNumber] != null)
                                {
                                    item = Game1.player.Items[slotNumber];
                                }
                                break;
                            }
                        }
                    }
                }
            }
            if (item is null)
                return;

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
            int width = GetWidth(item);
            if (equipped != null)
            {
                var hoverTitle = equipped.DisplayName;
                var hoverText = equipped.getDescription();
                //e.SpriteBatch.DrawString(Game1.dialogueFont, width.ToString(), Vector2.Zero, Color.White);
                IClickableMenu.drawHoverText(e.SpriteBatch, hoverText, Game1.smallFont, width, 0, -1, hoverTitle, -1, null, equipped, -1, null, -1, -1, -1, 1f, null, null, null, null, null, null, 1f, -1, -1);
            }
            if (equipped2 != null)
            {
                if(equipped is not null)
                    width += GetWidth(equipped);
                var hoverTitle = equipped2.DisplayName;
                var hoverText = equipped2.getDescription();
                IClickableMenu.drawHoverText(e.SpriteBatch, hoverText, Game1.smallFont, width, 0, -1, hoverTitle, -1, null, equipped2, -1, null, -1, -1, -1, 1f, null, null, null, null, null, null, 1f, -1, -1);
            }
            
        }

        private int GetWidth(Item item)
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

        private void GameLoop_GameLaunched(object sender, GameLaunchedEventArgs e)
        {
            var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is not null)
            {
                configMenu.Register(
                    mod: ModManifest,
                    reset: () => Config = new ModConfig(),
                    save: () => { Helper.WriteConfig(Config); }
                );
                var props = typeof(ModConfig).GetProperties().ToArray();
                var configMenuExt = Helper.ModRegistry.GetApi<IGMCMOptionsAPI>("jltaylor-us.GMCMOptions");

                foreach (var p in props)
                {
                    if (p.Name == "Debug")
                        continue;
                    if (p.PropertyType == typeof(bool))
                    {
                        configMenu.AddBoolOption(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => (bool)p.GetValue(Config),
                            setValue: value => { p.SetValue(Config, value); }
                        );
                    }
                    else if (p.PropertyType == typeof(int))
                    {
                        configMenu.AddNumberOption(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => (int)p.GetValue(Config),
                            setValue: value => p.SetValue(Config, value)
                        );
                    }
                    else if (p.PropertyType == typeof(float))
                    {
                        configMenu.AddNumberOption(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => (float)p.GetValue(Config),
                            setValue: value => p.SetValue(Config, value)
                        );
                    }
                    else if (p.PropertyType == typeof(double))
                    {
                        configMenu.AddTextOption(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => p.GetValue(Config).ToString(),
                            setValue: value => { if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d)) { p.SetValue(Config, d); } }
                        );
                    }
                    else if (p.PropertyType == typeof(string))
                    {
                        configMenu.AddTextOption(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => (string)p.GetValue(Config),
                            setValue: value => p.SetValue(Config, value)
                        );
                    }
                    else if (p.PropertyType == typeof(KeybindList))
                    {
                        configMenu.AddKeybindList(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => (KeybindList)p.GetValue(Config),
                            setValue: value => p.SetValue(Config, value)
                        );
                    }
                    else if (p.PropertyType == typeof(SButton))
                    {
                        configMenu.AddKeybind(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => (SButton)p.GetValue(Config),
                            setValue: value => p.SetValue(Config, value)
                        );
                    }
                    else if (p.PropertyType == typeof(Color) && configMenuExt is not null)
                    {
                        configMenuExt.AddColorOption(
                            mod: ModManifest,
                            name: () => { var t = Helper.Translation.Get(p.Name); return t.HasValue() ? t : AddSpaces(p.Name); },
                            tooltip: () => { var t = Helper.Translation.Get(p.Name + ".Desc"); return t.HasValue() ? t : null; },
                            getValue: () => (Color)p.GetValue(Config),
                            setValue: value => p.SetValue(Config, value)
                        );
                    }
                }
            }
        }

        public static string AddSpaces(string str)
        {
            if (str?.Length < 2)
                return str;
            string newStr = str[0].ToString();
            for (int i = 1; i < str.Length; i++)
            {
                char c = str[i];
                if (i < str.Length - 1)
                {
                    char c1 = str[i + 1];
                    char cm = str[i - 1];
                    if (c >= 'A' && c <= 'Z' && ((c1 >= 'a' && c1 <= 'z') || (cm >= 'a' && cm <= 'z')))
                    {
                        newStr += " ";
                    }
                }
                newStr += c;
            }
            return newStr;
        }

    }
}
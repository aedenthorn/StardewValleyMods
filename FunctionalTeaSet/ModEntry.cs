using CustomSeasoning;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley.GameData.Machines;
using StardewValley.GameData.Shops;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace FunctionalTeaSet
{
    /// <summary>The mod entry point.</summary>
    public partial class ModEntry : Mod
    {

        public static IMonitor SMonitor;
        public static IModHelper SHelper;
        public static ModConfig Config;

        public static ModEntry context;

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
            helper.Events.Content.AssetRequested += Content_AssetRequested;

            var harmony = new Harmony(ModManifest.UniqueID);
            harmony.PatchAll();

        }
        private void Content_AssetRequested(object sender, AssetRequestedEventArgs e)
        {
            if (!Config.ModEnabled)
                return;
            //SHelper.GameContent.InvalidateCache("Data/Shops");
            if (e.NameWithoutLocale.IsEquivalentTo("Data/Machines"))
            {
                e.Edit((IAssetData data) =>
                {
                    var dict = data.AsDictionary<string, MachineData>().Data;
                    dict["(O)341"] = new MachineData()
                    {
                        OutputRules = new List<MachineOutputRule>()
                        {
                            new MachineOutputRule()
                            {
                                Id = "Default_TeaLeaves",
                                Triggers = new List<MachineOutputTriggerRule>()
                                {
                                    new MachineOutputTriggerRule()
                                    {
                                        Id = "ItemPlacedInMachine",
                                        Trigger = MachineOutputTrigger.ItemPlacedInMachine,
                                        RequiredItemId = "(O)815",
                                        RequiredCount = Config.LeavesPerCup
                                    }
                                },
                                OutputItem = new List<MachineItemOutput>()
                                {
                                    new MachineItemOutput()
                                    {
                                        Id = "(O)614",
                                        ItemId = "(O)614"
                                    }
                                },
                                MinutesUntilReady = Config.TeaMinutes,

                            }
                        },
                        LoadEffects = new List<MachineEffects>()
                        {
                            new MachineEffects()
                            {
                                Sounds = new List<MachineSoundData>()
                                {
                                    new MachineSoundData()
                                    {
                                        Id = "steam"
                                    }
                                }
                            }
                        }
                    };
                    if (Config.ManualBrewCoffee)
                    {
                        dict["(BC)246"] = new MachineData()
                        {
                            OutputRules = new List<MachineOutputRule>()
                            {
                                new MachineOutputRule()
                                {
                                    Id = "Default_Coffee",
                                    Triggers = new List<MachineOutputTriggerRule>()
                                    {
                                        new MachineOutputTriggerRule()
                                        {
                                            Id = "ItemPlacedInMachine",
                                            Trigger = MachineOutputTrigger.ItemPlacedInMachine,
                                            RequiredItemId = "(O)433",
                                            RequiredCount = Config.BeansPerCup
                                        }
                                    },
                                    OutputItem = new List<MachineItemOutput>()
                                    {
                                        new MachineItemOutput()
                                        {
                                            Id = "(O)395",
                                            ItemId = "(O)395"
                                        }
                                    },
                                    MinutesUntilReady = Config.CoffeeMinutes,

                                }
                            },
                            LoadEffects = new List<MachineEffects>()
                            {
                                new MachineEffects()
                                {
                                    Sounds = new List<MachineSoundData>()
                                    {
                                        new MachineSoundData()
                                        {
                                            Id = "steam"
                                        }
                                    }
                                }
                            }
                        };
                    }
                });
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
            {
                e.Edit(asset =>
                {
                    var dict = asset.AsDictionary<string, ShopData>().Data;
                    if(Config.CoffeeMakerPrice >= 0 && dict.ContainsKey(Config.CoffeeMakerTrader))
                    {
                        dict[Config.CoffeeMakerTrader].Items.Add(new ShopItemData()
                        {
                            Id = "(BC)246",
                            ItemId = "(BC)246",
                            Price = string.IsNullOrEmpty(Config.CoffeeMakerCurrency) ? Config.CoffeeMakerPrice : -1,
                            TradeItemId = string.IsNullOrEmpty(Config.CoffeeMakerCurrency) ? null : Config.CoffeeMakerCurrency,
                            TradeItemAmount = string.IsNullOrEmpty(Config.CoffeeMakerCurrency) ? -1 : Config.CoffeeMakerPrice
                        });
                    }
                    if(Config.TeaSetPrice >= 0 && dict.ContainsKey(Config.TeaSetTrader))
                    {
                        dict[Config.TeaSetTrader].Items.Add(new ShopItemData()
                        {
                            Id = "(O)341",
                            ItemId = "(O)341",
                            Price = string.IsNullOrEmpty(Config.TeaSetCurrency) ? Config.TeaSetPrice : -1,
                            TradeItemId = string.IsNullOrEmpty(Config.TeaSetCurrency) ? null : Config.TeaSetCurrency,
                            TradeItemAmount = string.IsNullOrEmpty(Config.TeaSetCurrency) ? -1 : Config.TeaSetPrice
                        });
                    }
                });
            }
        }

        private static void InvalidateAssets()
        {
            SHelper.GameContent.InvalidateCache("Data/Machines");
            SHelper.GameContent.InvalidateCache("Data/Shops");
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
                            setValue: value => { p.SetValue(Config, value); InvalidateAssets(); }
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
                            setValue: value => { p.SetValue(Config, value); InvalidateAssets(); }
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
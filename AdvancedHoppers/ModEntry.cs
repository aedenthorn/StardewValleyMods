using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using xTile.Dimensions;
using Object = StardewValley.Object;


namespace AdvancedHoppers
{
    /// <summary>The mod entry point.</summary>
    public partial class ModEntry : Mod
    {

        public static IMonitor SMonitor;
        public static IModHelper SHelper;
        public static ModConfig Config;
        public static ModEntry context;
        public const string rotateKey = "aedenthorn.AdvancedHoppers/rotate";
        public const string reverseKey = "aedenthorn.AdvancedHoppers/reverse";
        public const string recipeKey = "aedenthorn.AdvancedHoppers/recipe";
        public const string timerKey = "aedenthorn.AdvancedHoppers/timer";
        public const string leftPath = "aedenthorn.AdvancedHoppers/left";
        public const string upPath = "aedenthorn.AdvancedHoppers/up";
        public const string rightPath = "aedenthorn.AdvancedHoppers/right";
        public static Texture2D LeftTexture => SHelper.GameContent.Load<Texture2D>(leftPath);
        public static Texture2D UpTexture => SHelper.GameContent.Load<Texture2D>(upPath);
        public static Texture2D RightTexture => SHelper.GameContent.Load<Texture2D>(rightPath);
        public static Vector2[] OffsetsToHopper => new Vector2[] { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) };
        public static Vector2[] OffsetsFromHopper => new Vector2[] { new(0, 1), new(-1, 0), new(0, -1), new(1, 0) };
        public static PerScreen<Object> craftingStation = new();
        public static List<Chest> pushChests = new();
        public static Dictionary<Object, List<Chest>> autoChests = new();

        public override void Entry(IModHelper helper)
        {
            Config = Helper.ReadConfig<ModConfig>();

            context = this;

            SMonitor = Monitor;
            SHelper = helper;

            helper.Events.GameLoop.GameLaunched += GameLoop_GameLaunched;
            helper.Events.Input.ButtonsChanged += Input_ButtonsChanged;
            helper.Events.Content.AssetRequested += Content_AssetRequested;
            helper.Events.Display.MenuChanged += Display_MenuChanged;
            helper.Events.GameLoop.OneSecondUpdateTicked += GameLoop_OneSecondUpdateTicked;

            var harmony = new Harmony(ModManifest.UniqueID);
            harmony.PatchAll();

        }

        private void GameLoop_OneSecondUpdateTicked(object sender, OneSecondUpdateTickedEventArgs e)
        {
            if(!Config.ModEnabled || !Context.IsWorldReady)
            {
                pushChests.Clear();
                autoChests.Clear();
                return;
            }
            for(int j = pushChests.Count - 1; j >= 0; j--)
            {
                var push = pushChests[j];
                if (!push.Items.Any(i => i is not null)) 
                {
                    pushChests.RemoveAt(j);
                    continue;
                }
                push.GetMutex().RequestLock(delegate
                {
                    bool found = false;
                    for (int i = 0; i < 4; i++)
                    {
                        var v = OffsetsToHopper[i];
                        if (push.Location.objects.TryGetValue(push.TileLocation + v, out var fromObj) && fromObj is Chest chest && chest.specialChestType.Value == Chest.SpecialChestTypes.AutoLoader && !chest.modData.ContainsKey(reverseKey))
                        {
                            found = true;
                            chest.GetMutex().RequestLock(delegate
                            {
                                try
                                {
                                    chest.GetMutex().ReleaseLock();

                                    for (int k = 0; k < push.Items.Count; k++)
                                    {
                                        if (push.Items[k] is Item item)
                                        {
                                            push.Items[k] = chest.addItem(item);
                                        }
                                    }
                                    chest.CheckAutoLoad(Game1.MasterPlayer);
                                }
                                catch (Exception ex)
                                {
                                    SMonitor.Log(ex.ToString());
                                }
                            });
                            
                        }
                    }
                    if (!found)
                    {
                        push.GetMutex().ReleaseLock();
                        pushChests.RemoveAt(j);
                    }
                });
                
            }
            foreach(var kvp in autoChests)
            {
                foreach(var chest in kvp.Value)
                {
                    chest.GetMutex().RequestLock(delegate
                    {
                        try
                        {
                            chest.GetMutex().ReleaseLock();
                            bool loaded = kvp.Key.AttemptAutoLoad(chest.Items, Game1.MasterPlayer);
                        }
                        catch
                        {
                        }
                    }, null);
                }
            }
            autoChests.Clear();
        }

        private void Display_MenuChanged(object sender, MenuChangedEventArgs e)
        {
            if (e.NewMenu is null)
                craftingStation.Value = null;
        }

        private void Content_AssetRequested(object sender, AssetRequestedEventArgs e)
        {
            if (!Config.ModEnabled)
            {
                return;
            }
            if (e.NameWithoutLocale.IsEquivalentTo(leftPath))
            {
                e.LoadFromModFile<Texture2D>("assets/Left.png", AssetLoadPriority.Exclusive);
            }
            if (e.NameWithoutLocale.IsEquivalentTo(upPath))
            {
                e.LoadFromModFile<Texture2D>("assets/Up.png", AssetLoadPriority.Exclusive);
            }
            if (e.NameWithoutLocale.IsEquivalentTo(rightPath))
            {
                e.LoadFromModFile<Texture2D>("assets/Right.png", AssetLoadPriority.Exclusive);
            }
        }

        private void Input_ButtonsChanged(object sender, ButtonsChangedEventArgs e)
        {
            if (!Config.ModEnabled || !Context.IsWorldReady || !Context.IsPlayerFree)
            {
                return;
            }
            if(Config.RotateKey.JustPressed() && Game1.currentLocation is GameLocation l && l.getObjectAtTile((int)Game1.currentCursorTile.X, (int)Game1.currentCursorTile.Y) is Chest chest && chest.QualifiedItemId == "(BC)275")
            {
                if (!SHelper.Input.IsDown(Config.ReverseModKey))
                {
                    if (!chest.modData.TryGetValue(rotateKey, out var r) || !int.TryParse(r, out var which))
                    {
                        which = 0;
                    }
                    which = (which + 1) % 4;
                    chest.modData[rotateKey] = which.ToString();
                    l.playSound("dwoop");
                    Suppress(Config.RotateKey);
                }
                else
                {
                    if (chest.modData.ContainsKey(reverseKey))
                    {
                        chest.Tint = Color.White;

                        chest.modData.Remove(reverseKey);
                    }
                    else
                    {
                        chest.Tint = Config.ReverseTint;
                        chest.modData[reverseKey] = "T";
                    }
                    l.playSound("Ship");
                    Suppress(Config.ReverseKey);
                }
            }
        }

        private void Suppress(KeybindList list)
        {
            foreach (var k in list.Keybinds)
            {
                foreach (var b in k.Buttons)
                {
                    if (!new SButton[] { SButton.LeftControl, SButton.LeftShift, SButton.LeftAlt, SButton.RightShift, SButton.RightControl, SButton.RightAlt, }.Contains(b))
                        SHelper.Input.Suppress(b);
                }
            }
        }
        private static void InvalidateAssets()
        {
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
                            setValue: value => { p.SetValue(Config, value); InvalidateAssets(); }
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
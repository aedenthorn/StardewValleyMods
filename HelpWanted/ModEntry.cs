using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Quests;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace HelpWanted
{
    /// <summary>The mod entry point.</summary>
    public partial class ModEntry : Mod
    {

        public static IMonitor SMonitor;
        public static IModHelper SHelper;
        public static ModConfig Config;

        public static bool skipBillboardConst;
        public static bool gettingQuestDetails;
        public static string dictPath = "aedenthorn.HelpWanted/dictionary";
        public static string pinTexturePath = "aedenthorn.HelpWanted/pin";
        public static string padTexturePath = "aedenthorn.HelpWanted/pad";
        public static ModEntry context;
        public static List<IQuestData> questList = new();
        public static List<IQuestData> modQuestList = new();
        public static Random random;

        public static Dictionary<string, JsonQuestData> modQuestDict = new();
        public static Dictionary<string, List<string>> cachedTextures = new();

        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            Config = Helper.ReadConfig<ModConfig>();

            context = this;

            SMonitor = Monitor;
            SHelper = helper;

            Helper.Events.GameLoop.GameLaunched += GameLoop_GameLaunched;
            Helper.Events.GameLoop.DayStarted += GameLoop_DayStarted;
            Helper.Events.Content.AssetRequested += Content_AssetRequested;
            Helper.Events.Input.ButtonPressed += Input_ButtonPressed;

            random = new Random();

            var harmony = new Harmony(ModManifest.UniqueID);
            harmony.PatchAll();
        }

        private void Input_ButtonPressed(object sender, StardewModdingAPI.Events.ButtonPressedEventArgs e)
        {
            if(Config.ModEnabled && e.Button == Config.ReloadQuestsButton)
            {
                ReloadQuests();
            }
        }

        private void Content_AssetRequested(object sender, StardewModdingAPI.Events.AssetRequestedEventArgs e)
        {
            if (!Config.ModEnabled)
                return;
            if (e.NameWithoutLocale.IsEquivalentTo(dictPath))
            {
                e.LoadFrom(() => new Dictionary<string, JsonQuestData>(), StardewModdingAPI.Events.AssetLoadPriority.Exclusive);
            }
        }

        public override object GetApi()
        {
            return new HelpWantedAPI();
        }

        private void GameLoop_DayStarted(object sender, StardewModdingAPI.Events.DayStartedEventArgs e)
        {
            ReloadQuests();
        }
        public void ReloadQuests()
        {
            if (!Config.ModEnabled || Utility.isFestivalDay(Game1.dayOfMonth, Game1.season))
                return;
            OrdersBillboard.slotList = null;
            var dict = Helper.GameContent.Load<Dictionary<string, JsonQuestData>>(dictPath);
            foreach(var kvp in dict)
            {
                var d = kvp.Value;
                if (Game1.random.Next(100) >= d.percentChance)
                    continue;
                try
                {
                    var q = new QuestData()
                    {
                        pinTexture = string.IsNullOrEmpty(d.pinTexturePath) ? GetTexture(d.quest.target, d.quest.questType.ToString(), "assets/pin.png") : Helper.GameContent.Load<Texture2D>(d.pinTexturePath),
                        padTexture = string.IsNullOrEmpty(d.padTexturePath) ? GetTexture(d.quest.target, d.quest.questType.ToString(), "assets/pad.png") : Helper.GameContent.Load<Texture2D>(d.padTexturePath),
                        pinColor = d.pinColor ?? GetRandomColor(),
                        padColor = d.padColor ?? GetRandomColor(),
                        icon = string.IsNullOrEmpty(d.iconPath) ? Game1.getCharacterFromName(d.quest.target).Portrait : Helper.GameContent.Load<Texture2D>(d.iconPath),
                        iconSource = d.iconSource,
                        iconColor = d.iconColor ?? Config.PortraitTint,
                        iconScale = d.iconScale,
                        iconOffset = d.iconOffset ?? Point.Zero,
                        quest = MakeQuest(d.quest)
                    };
                    modQuestList.Add(q);
                }
                catch (Exception ex)
                {
                    Monitor.Log($"Error loading custom quest {kvp.Key} :\n\n {ex}", LogLevel.Warn);
                }

            }
            Helper.Events.GameLoop.UpdateTicked += GameLoop_UpdateTicked;
        }

        private void GameLoop_UpdateTicked(object sender, StardewModdingAPI.Events.UpdateTickedEventArgs e)
        {
            Stopwatch s = Stopwatch.StartNew();
            questList.Clear();
            List<string> npcs = new List<string>();
            if (Game1.questOfTheDay is null)
            {
                RefreshQuestOfTheDay(random);
            }
            Rectangle iconRect = new Rectangle(0, 0, 64, 64);
            int tries = 0;
            for (int i = 0; i < Config.MaxQuests; i++)
            {
                if (modQuestList.Any())
                {
                    questList.Add(modQuestList[0]);
                    modQuestList.RemoveAt(0);
                    continue;
                }
                try
                {
                    //AccessTools.FieldRefAccess<Quest, Random>(Game1.questOfTheDay, "random") = random;
                    gettingQuestDetails = true;
                    Game1.questOfTheDay.reloadDescription();
                    Game1.questOfTheDay.reloadObjective();
                    gettingQuestDetails = false;
                    NPC npc = null;
                    QuestType questType = QuestType.ItemDelivery;
                    if (Game1.questOfTheDay is ItemDeliveryQuest)
                    {
                        npc = Game1.getCharacterFromName((Game1.questOfTheDay as ItemDeliveryQuest).target.Value);
                    }
                    else if (Game1.questOfTheDay is ResourceCollectionQuest)
                    {
                        npc = Game1.getCharacterFromName((Game1.questOfTheDay as ResourceCollectionQuest).target.Value);
                        questType = QuestType.ResourceCollection;
                    }
                    else if (Game1.questOfTheDay is SlayMonsterQuest)
                    {
                        npc = Game1.getCharacterFromName((Game1.questOfTheDay as SlayMonsterQuest).target.Value);
                        questType = QuestType.SlayMonster;
                    }
                    else if (Game1.questOfTheDay is FishingQuest)
                    {
                        npc = Game1.getCharacterFromName((Game1.questOfTheDay as FishingQuest).target.Value);
                        questType = QuestType.Fishing;
                    }
                    if (npc is not null && npc.canTalk())
                    {
                        if ((Config.OneOfEach && questList.Exists(q => q.quest.GetType() == Game1.questOfTheDay.GetType()) && questList.Count < QuestTypeCount()) || (Config.OneQuestPerVillager && npcs.Contains(npc.Name)) ||
                            (Config.AvoidMaxHearts && !Game1.IsMultiplayer && Game1.player.tryGetFriendshipLevelForNPC(npc.Name) >= Utility.GetMaximumHeartsForCharacter(npc) * 250) ||
                            (!npc.CanSocialize)
                        )
                        {
                            tries++;
                            if(tries > 100)
                            {
                                tries = 0;
                            }
                            else
                            {
                                i--;
                            }
                            RefreshQuestOfTheDay(random);
                            continue;
                        }
                        tries = 0;
                        npcs.Add(npc.Name);
                        Texture2D icon = npc.Portrait;
                        AddQuest(Game1.questOfTheDay, questType, icon, iconRect);
                    }
                }
                catch(Exception ex) 
                {
                    Monitor.Log($"Error loading quest:\n\n {ex}", LogLevel.Warn);
                }
                RefreshQuestOfTheDay(random);
            }
            modQuestList.Clear();
            Helper.Events.GameLoop.UpdateTicked -= GameLoop_UpdateTicked;
            Monitor.Log($"Loaded {questList.Count} quests in {s.ElapsedMilliseconds}ms", LogLevel.Info);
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
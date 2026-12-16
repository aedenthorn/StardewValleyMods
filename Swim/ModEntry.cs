using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.GameData.Shirts;
using StardewValley.Menus;
using StardewValley.Tools;
using System;
using System.Collections.Generic;
using System.Globalization;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Swim
{
    public partial class ModEntry : Mod
    {
        
        public static ModConfig Config;
        public static IMonitor SMonitor;
        public static IModHelper SHelper;
        //public static IJsonAssetsApi JsonAssets;
        public static ModEntry context;

        public const string monsterTypeKey = "aedenthorn.Swim/monsterType";

        public static PerScreen<Texture2D> OxygenBarTexture = new PerScreen<Texture2D>();
        public static readonly PerScreen<string> scubaMaskID = new PerScreen<string>();
        public static readonly PerScreen<string> scubaFinsID = new PerScreen<string>();
        public static readonly PerScreen<string> scubaTankID = new PerScreen<string>();
        public static readonly PerScreen<int> oxygen = new PerScreen<int>(() => 0);
        public static readonly PerScreen<int> lastUpdateMs = new PerScreen<int>(() => 0);
        public static readonly PerScreen<bool> willSwim = new PerScreen<bool>(() => false);
        public static readonly PerScreen<bool> isUnderwater = new PerScreen<bool>(() => false);
        public static readonly PerScreen<NPC> oldMariner = new PerScreen<NPC>();
        public static readonly PerScreen<bool> marinerQuestionsWrongToday = new PerScreen<bool>(() => false);
        public static readonly PerScreen<Random> myRand = new PerScreen<Random>(() => new Random());
        public static PerScreen<bool> locationIsPool = new PerScreen<bool>(() => false);

        //public static readonly PerScreen<Dictionary<string, DiveMap>> diveMaps = new PerScreen<Dictionary<string, DiveMap>>(() => new Dictionary<string, DiveMap>());
        public static Dictionary<string, DiveMap> diveMaps = new Dictionary<string, DiveMap>();

        public static Dictionary<string,bool> changeLocations = new Dictionary<string, bool> {
            {"Custom_UnderwaterMountain", false },
            {"Mountain", false },
            {"Town", false },
            {"Forest", false },
            {"Custom_UnderwaterBeach", false },
            {"Beach", false },
        };

        public static readonly PerScreen<List<Vector2>> bubbles = new PerScreen<List<Vector2>>(() => new List<Vector2>());

        private string[] diveLocations = new string[] {
            "Beach",
            "Forest",
            "Mountain",
            "Custom_UnderwaterBeach",
            "Custom_UnderwaterMountain",
            "Custom_ScubaCave",
            "Custom_ScubaAbigailCave",
            "Custom_ScubaCrystalCave",
        };

        public override void Entry(IModHelper helper)
        {           

            context = this;
            SMonitor = Monitor;
            SHelper = helper;

            Config = helper.ReadConfig<ModConfig>();

            // Without the config only option, the player would not be able to re-enable the mod after they disabled it because we never added the config options.
            helper.Events.GameLoop.GameLaunched += GameLoop_GameLaunched;

            helper.Events.GameLoop.UpdateTicked += GameLoop_UpdateTicked;
            helper.Events.Input.ButtonPressed += Input_ButtonPressed;
            helper.Events.GameLoop.DayStarted += GameLoop_DayStarted;
            helper.Events.GameLoop.SaveLoaded += GameLoop_SaveLoaded;
            helper.Events.GameLoop.DayEnding += GameLoop_DayEnding;
            helper.Events.Display.RenderedHud += Display_RenderedHud;
            helper.Events.Display.RenderedWorld += Display_RenderedWorld;
            helper.Events.Player.InventoryChanged += Player_InventoryChanged;
            helper.Events.Player.Warped += Player_Warped;
            helper.Events.Content.AssetRequested += Content_AssetRequested;

            var harmony = new Harmony(this.ModManifest.UniqueID);

            harmony.Patch(
               original: AccessTools.Method(typeof(Game1), nameof(Game1.pressUseToolButton)),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(Game1_pressUseToolButton_Prefix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(FarmerRenderer), nameof(FarmerRenderer.draw), new Type[] { typeof(SpriteBatch), typeof(FarmerSprite.AnimationFrame), typeof(int), typeof(Rectangle), typeof(Vector2), typeof(Vector2), typeof(float), typeof(int), typeof(Color), typeof(float), typeof(float), typeof(Farmer) }),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(FarmerRenderer_draw_Prefix)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(FarmerRenderer_draw_Postfix))
            );
            harmony.Patch(
               original: AccessTools.Method(typeof(FarmerSprite), "checkForFootstep"),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(FarmerSprite_checkForFootstep_Prefix))
            );
            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.startEvent)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_StartEvent_Postfix))
            );
            harmony.Patch(
               original: AccessTools.Method(typeof(Event), nameof(Event.exitEvent)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(Event_exitEvent_Postfix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(Farmer), "updateCommon"),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(Farmer_updateCommon_Prefix)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(Farmer_updateCommon_Postfix)),
               transpiler: new HarmonyMethod(typeof(ModEntry), nameof(Farmer_updateCommon_Transpiler))
            );
            
            harmony.Patch(
               original: AccessTools.Method(typeof(Farmer), nameof(Farmer.setRunning)),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(Farmer_setRunning_Prefix)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(Farmer_setRunning_Postfix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(Farmer), nameof(Farmer.changeIntoSwimsuit)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(Farmer_changeIntoSwimsuit_Postfix))
            );
            
            harmony.Patch(
               original: AccessTools.Method(typeof(Toolbar), nameof(Toolbar.draw), new Type[] { typeof(SpriteBatch) }),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(Toolbar_draw_Prefix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(Wand), nameof(Wand.DoFunction)),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(Wand_DoFunction_Prefix)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(Wand_DoFunction_Postfix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.draw)),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_draw_Prefix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.UpdateWhenCurrentLocation)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_UpdateWhenCurrentLocation_Postfix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.resetForPlayerEntry)),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_resetForPlayerEntry_Prefix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.isCollidingPosition), new Type[] { typeof(Rectangle), typeof(xTile.Dimensions.Rectangle), typeof(bool), typeof(int), typeof(bool), typeof(Character) }),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_isCollidingPosition_Prefix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.performTouchAction), new Type[] {typeof(string), typeof(Vector2)}),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_performTouchAction_Prefix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.performTouchAction), new Type[] { typeof(string[]), typeof(Vector2) }),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_performTouchAction_PrefixArray))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.checkAction)),
               prefix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_checkAction_Prefix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.isCollidingPosition), new Type[] { typeof(Rectangle), typeof(xTile.Dimensions.Rectangle), typeof(bool), typeof(int), typeof(bool), typeof(Character), typeof(bool), typeof(bool), typeof(bool), typeof(bool) }),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_isCollidingPosition_Postfix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(GameLocation), nameof(GameLocation.sinkDebris)),
               postfix: new HarmonyMethod(typeof(ModEntry), nameof(GameLocation_sinkDebris_Postfix))
            );

            harmony.Patch(
               original: AccessTools.Method(typeof(FarmerRenderer), nameof(FarmerRenderer.drawHairAndAccesories)),
               transpiler: new HarmonyMethod(typeof(ModEntry), nameof(FarmerRenderer_drawHairAndAccessories_Transpiler))
            );
            harmony.PatchAll();
        }

        private void Content_AssetRequested(object sender, AssetRequestedEventArgs e)
        {
            if (e.NameWithoutLocale.StartsWith("aedenthorn.Swim/Fishies"))
            {
                e.LoadFromModFile<Texture2D>($"assets/{e.NameWithoutLocale.ToString().Substring("aedenthorn.Swim/".Length)}.png", AssetLoadPriority.Exclusive);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Portraits\\Mariner"))
            {
                e.LoadFrom(() => {return Game1.content.Load<Texture2D>("Portraits\\Gil");}, AssetLoadPriority.Low);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Shirts"))
            {
                e.Edit((Action<IAssetData>)delegate (IAssetData assetData)
                {

                    var dict = assetData.AsDictionary<string, ShirtData>().Data;
                    dict["Swim_ScubaTank"] = new ShirtData(){
                        Name = "Swim_ScubaTank",
                        DisplayName = SHelper.Translation.Get("scubatank-name"),
                        Description = SHelper.Translation.Get("scubatank-desc"),
                        Price = 50000,
                        Texture = "aedenthorn.Swim/shirts",
                        SpriteIndex = 0
                    };
                });
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Boots"))
            {
                e.Edit((Action<IAssetData>)delegate (IAssetData assetData)
                {

                    var dict = assetData.AsDictionary<string, string>().Data;
                    dict["Swim_ScubaFins"] = $"Swim_ScubaFins/{SHelper.Translation.Get("scubafins-desc")}/50000/0/0/2/{SHelper.Translation.Get("scubafins-name")}/aedenthorn.Swim\\shoeColors/0/aedenthorn.Swim\\boots";
                });
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("Data/Hats"))
            {
                e.Edit((Action<IAssetData>)delegate (IAssetData assetData)
                {
                    var dict = assetData.AsDictionary<string, string>().Data;
                    dict["Swim_ScubaMask"] = $"Scuba Mask/{SHelper.Translation.Get("scubamask-desc")}/true/true//{SHelper.Translation.Get("scubamask-name")}/0/aedenthorn.Swim\\hats";
                });
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("aedenthorn.Swim\\hats"))
            {
                e.LoadFromModFile<Texture2D>("assets/hats.png", AssetLoadPriority.Exclusive);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("aedenthorn.Swim\\boots"))
            {
                e.LoadFromModFile<Texture2D>("assets/boots.png", AssetLoadPriority.Exclusive);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("aedenthorn.Swim\\shirts"))
            {
                e.LoadFromModFile<Texture2D>("assets/shirts.png", AssetLoadPriority.Exclusive);
            }
            else if (e.NameWithoutLocale.IsEquivalentTo("aedenthorn.Swim\\shoeColors"))
            {
                e.LoadFromModFile<Texture2D>("assets/shoeColors.png", AssetLoadPriority.Exclusive);
            }
        }



        public override object GetApi()
        {
            return new SwimModApi(SMonitor, this);
        }
    }
}

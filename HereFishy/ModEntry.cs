using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Tools;
using System.Collections.Generic;
using System.IO;
using Object = StardewValley.Object;

namespace HereFishy
{
	public partial class ModEntry : Mod
	{
		internal static IMonitor SMonitor;
		internal static IModHelper SHelper;
		internal static ModConfig Config;

		internal static ModEntry context;

        public static PerScreen<FishyData> currentFishy = new(() => new());

        public static Dictionary<string, SoundEffect> soundDict = new();

        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
		{
			Config = Helper.ReadConfig<ModConfig>();

			context = this;

			SMonitor = Monitor;
			SHelper = helper;

			foreach(var s in new string[] { "fishy", "fishy_female", "fishy_male", "wee" })
			{
				var path = Path.Combine(Helper.DirectoryPath, $"{s}.wav");
                if (!File.Exists(path))
                {
                    path = Path.Combine(Helper.DirectoryPath, "assets", $"{s}.wav");
                }
                if (File.Exists(path))
				{
					soundDict[s] = SoundEffect.FromStream(new FileStream(path, FileMode.Open));
                }
            }

			helper.Events.GameLoop.GameLaunched += GameLoop_GameLaunched;
			Helper.Events.Display.RenderedWorld += Display_RenderedWorld;
			Helper.Events.GameLoop.UpdateTicking += GameLoop_UpdateTicking;
			Helper.Events.Input.ButtonPressed += Input_ButtonPressed;
		}

		private void Input_ButtonPressed(object sender, ButtonPressedEventArgs e)
		{
			if (!Config.EnableMod || !Context.IsWorldReady)
				return;

			if (e.Button == Config.TriggerButton)
			{
				if (currentFishy.Value?.hereFishying != true)
				{
					if (Context.CanPlayerMove && (!Config.RequireRod || Game1.player.CurrentTool is FishingRod))
					{
						try
						{
							Vector2 mouseTile = Game1.currentCursorTile;
							int x = (int)mouseTile.X;
							int y = (int)mouseTile.Y;
							currentFishy.Value = new();
							if (Game1.currentLocation.canFishHere() && Game1.currentLocation.isTileFishable(x, y) && !Game1.player.currentLocation.Objects.ContainsKey(mouseTile) && (Game1.player.CurrentTool is FishingRod || !Game1.player.currentLocation.isTileBuildingFishable(x, y)))
							{
								SMonitor.Log($"here fishy fishy {x},{y}");
								if (Game1.player.Stamina > 0f || Config.StaminaCost <= 0f)
								{
                                    currentFishy.Value.beginnersRod = Game1.player.CurrentTool is FishingRod rod ? rod.UpgradeLevel == 1 : false;
									HereFishyFishy(Game1.player, x, y);
								}
								else
								{
									Game1.player.doEmote(36);
									Game1.staminaShakeTimer = 1000;
								}
							}
						}
						catch
						{
							SMonitor.Log($"error getting water tile");
						}
					}
				}
				else
				{
					if (currentFishy.Value.canPerfect)
					{
                        currentFishy.Value.perfect = true;
                        currentFishy.Value.sparklingText = new SparklingText(Game1.dialogueFont, Game1.content.LoadString("Strings\\UI:BobberBar_Perfect"), Color.Yellow, Color.White, false, 0.1, 1500, -1, 500, 1f);
						Game1.playSound("jingle1");
					}
				}
			}
		}

		private void GameLoop_UpdateTicking(object sender, UpdateTickingEventArgs e)
		{
			if (!Config.EnableMod || !Context.IsWorldReady)
				return;

			for (int i = currentFishy.Value.animations.Count - 1; i >= 0; i--)
			{
				if (currentFishy.Value.animations[i].update(Game1.currentGameTime))
				{
                    currentFishy.Value.animations.RemoveAt(i);
				}
			}
			if (currentFishy.Value.sparklingText != null && currentFishy.Value.sparklingText.update(Game1.currentGameTime))
			{
                currentFishy.Value.sparklingText = null;
			}
			if (currentFishy.Value.fishCaught)
            {
                Item fish = ItemRegistry.Create(currentFishy.Value.whichFish, 1, currentFishy.Value.fishQuality);

				if (!currentFishy.Value.who.addItemToInventoryBool(fish))
				{
					Game1.createItemDebris(fish, currentFishy.Value.who.getStandingPosition(), 0, currentFishy.Value.who.currentLocation);
				}
                currentFishy.Value.fishCaught = false;
			}
		}

		private void Display_RenderedWorld(object sender, RenderedWorldEventArgs e)
		{
			if (!Config.EnableMod || !Context.IsWorldReady)
				return;

			for (int i = currentFishy.Value.animations.Count - 1; i >= 0; i--)
			{
                currentFishy.Value.animations[i].draw(e.SpriteBatch, false, 0, 0, 1f);
			}
			if (currentFishy.Value.sparklingText != null && currentFishy.Value.who != null)
			{
                currentFishy.Value.sparklingText.draw(e.SpriteBatch, Game1.GlobalToLocal(Game1.viewport, currentFishy.Value.who.Position + new Vector2(-64f, -352f)));
			}
		}

		private void GameLoop_GameLaunched(object sender, GameLaunchedEventArgs e)
		{
			// get Generic Mod Config Menu's API (if it's installed)
			var configMenu = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
			if (configMenu is null)
				return;

			// register mod
			configMenu.Register(
				mod: ModManifest,
				reset: () => Config = new ModConfig(),
				save: () => Helper.WriteConfig(Config)
			);

			configMenu.AddBoolOption(
				mod: ModManifest,
				name: () => SHelper.Translation.Get("GMCM.ModEnabled.Name"),
				getValue: () => Config.EnableMod,
				setValue: value => Config.EnableMod = value
			);
			configMenu.AddKeybind(
				mod: ModManifest,
				name: () => SHelper.Translation.Get("GMCM.TriggerButton.Name"),
				getValue: () => Config.TriggerButton,
				setValue: value => Config.TriggerButton = value
			);
			configMenu.AddBoolOption(
				mod: ModManifest,
				name: () => SHelper.Translation.Get("GMCM.PlaySound.Name"),
				getValue: () => Config.PlaySound,
				setValue: value => Config.PlaySound = value
			);
			configMenu.AddBoolOption(
				mod: ModManifest,
				name: () => SHelper.Translation.Get("GMCM.PlayGenderedSound.Name"),
				getValue: () => Config.PlayGenderedSound,
				setValue: value => Config.PlayGenderedSound = value
			);
			configMenu.AddNumberOption(
				mod: ModManifest,
				name: () => SHelper.Translation.Get("GMCM.StaminaCost.Name"),
				getValue: () => Config.StaminaCost,
				setValue: value => Config.StaminaCost = value
			);
			configMenu.AddBoolOption(
				mod: ModManifest,
				name: () => SHelper.Translation.Get("GMCM.AllowMovement.Name"),
				getValue: () => Config.AllowMovement,
				setValue: value => Config.AllowMovement = value
			);
			configMenu.AddBoolOption(
				mod: ModManifest,
				name: () => SHelper.Translation.Get("GMCM.RequireRod.Name"),
				getValue: () => Config.RequireRod,
				setValue: value => Config.RequireRod = value
			);
		}
	}
}

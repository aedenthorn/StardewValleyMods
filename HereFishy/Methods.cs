using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Audio;
using StardewValley.BellsAndWhistles;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Objects;
using StardewValley.TokenizableStrings;
using StardewValley.Tools;
using System;
using System.Collections.Generic;
using Object = StardewValley.Object;

namespace HereFishy
{
	public partial class ModEntry
	{
		private static async void HereFishyFishy(Farmer who, int x, int y)
		{
			List<FarmerSprite.AnimationFrame> animationFrames = new()
			{
				new FarmerSprite.AnimationFrame(94, 100, false, who.FacingDirection == 3, null, false).AddFrameAction(delegate (Farmer f)
				{
					f.jitterStrength = 2f;
				})
			};
			var cf = currentFishy.Value;
			cf.fromFishPond = who.currentLocation.isTileBuildingFishable(x, y);
            cf.hereFishying = true;
			if (Config.PlaySound)
			{
				string which = "fishy_male";
				if (Config.PlayGenderedSound)
				{
					which = (who.Gender == Gender.Female ? "fishy_female" : "fishy_male");
                    if (!soundDict.ContainsKey(which))
					{
						which = "fishy_male";
					}
                }
                if (soundDict.TryGetValue(which, out var fishySound)) 
				{
					fishySound.Play();
				}
                else if (soundDict.TryGetValue("fishy", out fishySound)) 
				{
					fishySound.Play();
				}
			}
			who.completelyStopAnimatingOrDoingAction();
			who.CanMove = Config.AllowMovement;
			who.forceTimePass = true;
			who.jitterStrength = 2f;
			who.FacingDirection = 2;
			who.FarmerSprite.setCurrentAnimation(animationFrames.ToArray());
			who.FarmerSprite.PauseForSingleAnimation = true;
			who.FarmerSprite.loop = true;
			who.FarmerSprite.loopThisAnimation = true;
			who.Sprite.currentFrame = 94;

			await System.Threading.Tasks.Task.Delay(1793);

			cf.canPerfect = true;
            cf.perfect = false;

			who.synchronizedJump(8f);

			float stamina = who.Stamina;

			who.Stamina = Math.Max(0, who.Stamina - Config.StaminaCost);
			who.checkForExhaustion(stamina);

			await System.Threading.Tasks.Task.Delay(100);

            cf.canPerfect = false;

			await System.Threading.Tasks.Task.Delay(900);

			who.stopJittering();
			who.completelyStopAnimatingOrDoingAction();
			who.forceCanMove();
			who.CanMove = Config.AllowMovement;
			who.forceTimePass = true;
            cf.hereFishying = false;

			await System.Threading.Tasks.Task.Delay(Game1.random.Next(500, 1000));
            FishingRod rod = who.CurrentTool as FishingRod;
            string text;
            if (rod == null)
            {
                text = null;
            }
            else
            {
                Object bait = rod.GetBait();
                text = ((bait != null) ? bait.QualifiedItemId : null);
            }
            cf.baitId = text;
            Item item = who.currentLocation.getFish(0, null, (int)Math.Round(Vector2.Distance(who.Tile, new Vector2(x, y))), who, 0, new Vector2(x, y), who.currentLocation.Name);

			if (item == null || item.ParentSheetIndex <= 0)
			{
				item = new Object(Game1.random.Next(167, 173).ToString(), 1);
			}
            cf.animations.Clear();
            cf.who = who;
            cf.whichFish = item.QualifiedItemId;
			cf.objectData = ItemRegistry.GetDataOrErrorItem(cf.whichFish);
            cf.objectTexture = cf.objectData.IsErrorItem ? Game1.mouseCursors : cf.objectData.GetTexture() ?? Game1.objectSpriteSheet;
			Dictionary<string, string> data = Game1.content.Load<Dictionary<string, string>>("Data\\Fish");
			string[] array = null;

			if (data.ContainsKey(cf.whichFish))
			{
				array = data[cf.whichFish].Split('/');
			}

			bool nonfish = false;

			if (item is Furniture)
			{
				nonfish = true;
			}
			else if (item.HasContextTag("fish_nonfish"))
			{
				nonfish = true;
			}
			else if (Utility.IsNormalObjectAtParentSheetIndex(item, item.ItemId) && data.ContainsKey(item.ItemId))
			{
				if (!int.TryParse(data[item.ItemId].Split('/')[1], out _))
				{
					nonfish = true;
				}
			}
			else
			{
				nonfish = true;
			}
            cf.fishSize = 0;
            cf.fishQuality = 0;
            cf.fishDifficulty = 0;
			if(array != null && !nonfish)
			{
				try
				{
					float fishDifficulty = Convert.ToInt32(array[1]);
					int minFishSize = Convert.ToInt32(array[3]);
					int maxFishSize = Convert.ToInt32(array[3]);
					int minimumSizeContribution = 1 + who.FishingLevel / 2;

					float fFishSize = 1f;
					fFishSize *= Game1.random.Next(minimumSizeContribution, Math.Max(6, minimumSizeContribution)) / 5f;
					if (item is Object @object && @object.scale.X == 1f)
					{
						fFishSize *= 1.2f;
					}
					fFishSize *= 1f + Game1.random.Next(-10, 11) / 100f;
					fFishSize = Math.Max(0f, Math.Min(1f, fFishSize));
                    cf.fishSize = (int)(minFishSize + (maxFishSize - minFishSize) * fFishSize);
                    cf.fishSize++;
                    cf.fishQuality = (fFishSize < 0.33) ? 0 : ((fFishSize < 0.66) ? 1 : 2);
                    cf.fishQuality = cf.fishQuality switch
					{
						>= 4 => 4,
						>= 2 => cf.perfect ? 4 : 2,
						>= 1 => cf.perfect ? 2 : 1,
						_ => 0
					};
					if (cf.beginnersRod)
					{
                        cf.fishQuality = 0;
                        cf.fishSize = minFishSize;
					}
				}
				catch
				{
					context.Monitor.Log($"Error getting fish size from {data[cf.whichFish]}", LogLevel.Error);
				}
			}
            cf.isBossFish = item.TryGetTempData("IsBossFish", out cf.isBossFish);
            cf.numberOfFishCaught = ((!cf.isBossFish && cf.baitId == "(O)774" && Game1.random.NextDouble() < 0.25 + Game1.player.DailyLuck / 2.0) ? 2 : 1);
            if (cf.baitId == "(O)ChallengeBait")
            {
                cf.numberOfFishCaught = 3;
            }
			context.Monitor.Log($"pulling fish {cf.whichFish} {cf.fishSize} {who.Name} {x},{y}");
			if (who.IsLocalPlayer)
			{
				if (array != null && !nonfish)
				{
					float experience = (cf.fishQuality + 1) * 3 + (int)cf.fishDifficulty / 3;

					if(cf.perfect)
					{
						experience *= 2.4f;
					}
					if (cf.isBossFish)
					{
						experience *= 5f;
					}
					who.gainExperience(1, (int)experience);
				}
				else
				{
					who.gainExperience(1, 3);
				}
			}
            if (Config.PlaySound & soundDict.TryGetValue("wee", out var weeSound))
            {
                weeSound.Play();
            }
            CreateAnimation(cf.objectTexture, cf.objectData is null ? 1384 : item.ParentSheetIndex, x * 64, y * 64, who, 0.002f, "tinyWhip", PlayerCaughtFishEndFunction);
			if (cf.numberOfFishCaught > 1)
			{
				for (int i = 1; i < cf.numberOfFishCaught; i++)
				{
					CreateAnimation(cf.objectTexture, cf.objectData is null ? 1384 : item.ParentSheetIndex, x * 64, y * 64, who, 0.0008f - (float)i * 0.0001f, "fishSlap");
				}
			}
		}

		static void CreateAnimation(Texture2D texture, int parentSheetIndex, float x, float y, Farmer who, float gravity, string endSound, Action<int> endFunction = null)
		{
			float distance = y - (who.StandingPixel.Y - 64);
			float height = Math.Abs(distance + 256f + 32f);
			float velocity = (float)Math.Sqrt(2f * gravity * height);
			float t = (float)(Math.Sqrt(2f * (height - distance) / gravity) + (velocity / gravity));
			float xVelocity = t != 0f ? (who.Position.X - x) / t : 0f;

            currentFishy.Value.animations.Add(new TemporaryAnimatedSprite(texture.Name, Game1.getSourceRectForStandardTileSheet(texture, parentSheetIndex, 16, 16), t, 1, 0, new Vector2(x, y), false, false, y / 10000f, 0f, Color.White, 4f, 0f, 0f, 0f, false)
			{
				motion = new Vector2(xVelocity, -velocity),
				acceleration = new Vector2(0f, gravity),
				timeBasedMotion = true,
				endFunction = endFunction is not null ? new TemporaryAnimatedSprite.endBehavior(endFunction) : null,
				endSound = endSound
			});
		}

		public static void PlayerCaughtFishEndFunction(int _)
		{
			var cf = currentFishy.Value;
            context.Monitor.Log($"caught fish end");
            cf.fishCaught = true;
            cf.who.Halt();
            cf.who.armOffset = Vector2.Zero;
            cf.recordSize = cf.who.caughtFish(cf.whichFish, cf.fishSize, false, cf.numberOfFishCaught);
            cf.who.faceDirection(2);
            bool firstCatch = cf.whichFish.StartsWith("(O)") && !cf.who.fishCaught.ContainsKey(cf.whichFish) && !cf.whichFish.Equals("(O)388") && !cf.whichFish.Equals("(O)390");
            if (!Game1.isFestival())
            {
                cf.recordSize = cf.who.caughtFish(cf.whichFish, cf.fishSize, cf.fromFishPond, cf.numberOfFishCaught);
                cf.who.faceDirection(2);
            }
            else
            {
                Game1.currentLocation.currentEvent.caughtFish(cf.whichFish, cf.fishSize, cf.who);
                cf.fishCaught = false;
            }
            if (cf.isBossFish)
            {
                Game1.showGlobalMessage(Game1.content.LoadString("Strings\\StringsFromCSFiles:FishingRod.cs.14068"));
                Game1.Multiplayer.globalChatInfoMessage("CaughtLegendaryFish", new string[]
                {
                        cf.who.Name,
                        TokenStringBuilder.ItemName(cf.whichFish, null)
                });
            }
            else if (cf.recordSize)
            {
                cf.sparklingText = new SparklingText(Game1.dialogueFont, Game1.content.LoadString("Strings\\StringsFromCSFiles:FishingRod.cs.14069"), Color.LimeGreen, Color.Azure, false, 0.1, 2500, -1, 500, 1f);
                if (!firstCatch)
                {
                    cf.who.playNearbySoundLocal("newRecord", null, SoundContext.Default);
                }
            }
            else
            {
                cf.who.playNearbySoundLocal("fishSlap", null, SoundContext.Default);
            }
            if (firstCatch && cf.who.fishCaught.ContainsKey(cf.whichFish))
            {
                cf.sparklingText = new SparklingText(Game1.dialogueFont, Game1.content.LoadString("Strings\\1_6_Strings:FirstCatch"), new Color(200, 255, 220), Color.White, false, 0.1, 2500, -1, 500, 1f);
                cf.who.playNearbySoundLocal("discoverMineral", null, SoundContext.Default);
            }
            cf.who.CanMove = true;
		}
	}
}

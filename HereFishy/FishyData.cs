using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.GameData.Objects;
using StardewValley.ItemTypeDefinitions;
using System.Collections.Generic;

namespace HereFishy
{
    public class FishyData
    {
        public List<TemporaryAnimatedSprite> animations = new();
        public bool beginnersRod;
        public bool fromFishPond;
        public SparklingText sparklingText;
        public int numberOfFishCaught;
        public Farmer who;
        public ParsedItemData objectData;
        public Texture2D objectTexture;
        public string whichFish;
        public string baitId;
        public int fishSize;
        public bool recordSize;
        public bool perfect;
        public int fishQuality;
        public bool fishCaught;
        public bool isBossFish;
        public float fishDifficulty;
        public bool canPerfect;
        public bool hereFishying;
    }
}
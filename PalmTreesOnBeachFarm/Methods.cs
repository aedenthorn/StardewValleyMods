
using Microsoft.Xna.Framework;
using StardewValley;
using System.IO;
using xTile;
using xTile.Tiles;

namespace PalmTreesOnBeachFarm
{
    public partial class ModEntry
    {
        public static int ChangeTreeType(int random, GameLocation location, Vector2 tile)
        {
            if (!Config.ModEnabled || location is not Farm f || Game1.whichFarm != 6)
                return random;
            var backTiles = f.Map.GetLayer("Back")?.Tiles;
            if (backTiles is not null && backTiles.Array.GetLength(0) > tile.X && backTiles.Array.GetLength(1) > tile.Y && backTiles[(int)tile.X, (int)tile.Y] is StaticTile bt && bt.TileSheet.ImageSource.Contains("island"))
            {
                SMonitor.Log($"Changing random tree at {tile} to palm tree in GameLocation.spawnWeedsAndStones");

                return 5;
            }
            return random;
        }
    }
}
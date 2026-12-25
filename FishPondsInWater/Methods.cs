
using Microsoft.Xna.Framework;
using StardewValley;

namespace FishPondsInWater
{
    public partial class ModEntry
    {
        public static bool IsBuildable(bool result, GameLocation l, string typeId, Vector2 tile)
        {
            if (!Config.ModEnabled || result || typeId != "FishPond" || !waterTile.Value)
                return result;
            return true;
        }
    }
}
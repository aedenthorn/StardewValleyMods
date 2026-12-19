using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using System;
using System.Linq;
using Object = StardewValley.Object;

namespace WalkThroughSmallTrees
{
    public partial class ModEntry
    {
        public static bool SetCornerCollided(bool value, int which)
        {
            whichCollided.Value = which;
            return value;
        }
        public static int AdjustDrawPos(int value, Tree tree)
        {
            if(!Config.ModEnabled || tree.Location is not GameLocation l || !l.farmers.Any(f => f.GetBoundingBox().Intersects(tree.getBoundingBox())))
                return value;
            return value - 40;
        }
    }
}
using Microsoft.Xna.Framework;
using StardewValley.Objects;

namespace FishTankCapacity
{
    public partial class ModEntry
    {
        private static string GetItemCountCheck(string id)
        {
            if (!Config.ModEnabled || !DecorationDict.ContainsKey(id))
            {
                return id;
            }
            return "this.is.not.an.item.id";
        }

        public static void AdjustPos(FishTankFurniture instance, ref Vector2 pos, int width, int height)
        {
            int x = (int)pos.X;
            int y = (int)pos.Y;
            if (x < width / 2)
            {
                x = width / 2;
            }
            var bounds = instance.GetTankBounds();
            if (x > bounds.Width / 4 - width / 2)
            {
                x = bounds.Width / 4 - width / 2;
            }
            if(y > bounds.Height / 4 - height)
            {
                y = bounds.Height / 4 - height;
            }
            pos = new(x, y);
        }
    }
}
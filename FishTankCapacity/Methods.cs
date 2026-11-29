using Microsoft.Xna.Framework;
using StardewValley;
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
            pos = new(x, y);
        }
        public static bool ShiftItem(Item item, Vector2 pos, int h, int v)
        {
            if (!item.modData.TryGetValue(dataKey, out var str))
                return false;
            char sep = str.Contains('|') ? '|' : ':';
            var split = str.Split(sep);
            if (split.Length != 2)
                return false;
            item.modData[dataKey] = $"{split[0]}{sep}{pos.X + h},{pos.Y + v}";
            return true;
        }
    }
}
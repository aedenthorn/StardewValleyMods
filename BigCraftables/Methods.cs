using StardewValley;
using StardewValley.Objects;
using System;
using Object = StardewValley.Object;

namespace BigCraftables
{
    public partial class ModEntry
    {
        private static bool IsMain(GameLocation location, string id, int x, int y)
        {
            return CouldBeBig(location, id, x + 1, y) && CouldBeBig(location, id, x, y + 1) && CouldBeBig(location, id, x + 1, y + 1);
        }

        private static bool TryGetMain(GameLocation location, string id, int x, int y, out int X, out int Y)
        {
            if(CouldBeBig(location, id, x - 1, y - 1) && CouldBeBig(location, id, x, y - 1) && CouldBeBig(location, id, x - 1, y)) //BR
            {
                X = x - 1;
                Y = y - 1;
                return true;
            }
            if(CouldBeBig(location, id, x, y - 1) && CouldBeBig(location, id, x + 1, y - 1) && CouldBeBig(location, id, x + 1, y)) //BL
            {
                X = x;
                Y = y - 1;
                return true;
            }
            if(CouldBeBig(location, id, x - 1, y) && CouldBeBig(location, id, x - 1, y + 1) && CouldBeBig(location, id, x, y + 1)) //TR
            {
                X = x - 1;
                Y = y;
                return true;
            }
            X = 0;
            Y = 0;
            return false;
        }

        private static bool CouldBeBig(GameLocation location, string id, int x, int y)
        {
            return location.Objects.TryGetValue(new(x, y), out var obj) && obj.QualifiedItemId == id && !obj.modData.ContainsKey(bigKey);
        }

        private static void SetMain(GameLocation location, Object instance, string path, int x, int y)
        {
            instance.modData[bigKey] = path;
            location.Objects[new(x + 1, y)].modData[bigKey] = $":{x},{y}";
            location.Objects[new(x, y + 1)].modData[bigKey] = $":{x},{y}";
            location.Objects[new(x + 1, y + 1)].modData[bigKey] = $":{x},{y}";
        }
    }
}
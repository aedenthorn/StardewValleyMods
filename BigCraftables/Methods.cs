using Microsoft.Xna.Framework;
using StardewValley;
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
            SMonitor.Log($"Setting {instance.ItemId} at {location.Name} {x},{y} to big");

            instance.modData[bigKey] = path;
            location.Objects[new(x + 1, y)].modData[bigKey] = $":{x},{y}";
            location.Objects[new(x, y + 1)].modData[bigKey] = $":{x},{y}";
            location.Objects[new(x + 1, y + 1)].modData[bigKey] = $":{x},{y}";
        }
        private static Vector2 GetBigLocation(Object instance, string data)
        {
            return !data.StartsWith(":") ? instance.TileLocation : GetTile(data);
        }

        private static void RemoveBig(GameLocation l, Vector2 tile)
        {
            if (l is null)
            {
                SMonitor.Log("Location is null, can't remove big");
                return;
            }
            if (l.Objects.TryGetValue(tile, out var o))
            {
                o.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile}");
            }
            if (l.Objects.TryGetValue(tile + new Vector2(1, 0), out o))
            {
                o.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile + new Vector2(1, 0)}");
            }
            if (l.Objects.TryGetValue(tile + new Vector2(0, 1), out o))
            {
                o.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile + new Vector2(0, 1)}");
            }
            if (l.Objects.TryGetValue(tile + new Vector2(1, 1), out o))
            {
                o.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile + new Vector2(1, 1)}");
            }
        }
        private static Vector2 GetTile(string data)
        {
            var split = data[1..].Split(',');
            int x = int.Parse(split[0]);
            int y = int.Parse(split[1]);
            return new(x, y);
        }

    }
}
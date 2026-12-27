using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Objects;
using Object = StardewValley.Object;

namespace BigCraftables
{
    public partial class ModEntry
    {
        private static bool IsMain(GameLocation location, string id, int x, int y)
        {
            return CouldBeBig(location, id, x, y) && CouldBeBig(location, id, x + 1, y) && CouldBeBig(location, id, x, y + 1) && CouldBeBig(location, id, x + 1, y + 1);
        }

        private static bool TryGetMain(GameLocation location, string id, int x, int y, out int X, out int Y)
        {
            for(int xo = 0; xo >= -1; xo--)
            {
                for (int yo = 0; yo >= -1; yo--)
                {
                    X = x + xo;
                    Y = y + yo;
                    if (CouldBeBig(location, id, X, Y) && CouldBeBig(location, id, X + 1, Y) && CouldBeBig(location, id, X, Y + 1) && CouldBeBig(location, id, X + 1, Y + 1))
                    {
                        return true;
                    }
                }
            }
            X = 0;
            Y = 0;
            return false;
        }

        private static bool CouldBeBig(GameLocation location, string id, int x, int y)
        {
            return location.Objects.TryGetValue(new(x, y), out var obj) && obj.QualifiedItemId == id && !obj.modData.ContainsKey(bigKey);
        }

        private static bool TrySetMain(GameLocation location, string id, int x, int y)
        {
            if (!BigCraftableDictionary.TryGetValue(id, out var data) || !IsMain(location, id, x, y))
                return false;
            SMonitor.Log($"Setting object at {location.Name} {x},{y} to big");

            location.Objects[new(x, y)].modData[bigKey] = data.TexturePath ?? "null";
            location.Objects[new(x + 1, y)].modData[bigKey] = $":{x},{y}";
            location.Objects[new(x, y + 1)].modData[bigKey] = $":{x},{y}";
            location.Objects[new(x + 1, y + 1)].modData[bigKey] = $":{x},{y}";
            return true;
        }
        private static Vector2 GetBigLocation(Object instance, string data)
        {
            return data?.StartsWith(":") != true ? instance.TileLocation : GetTile(data);
        }

        private static void RemoveBig(GameLocation l, Vector2 tile)
        {
            if (l is null)
            {
                SMonitor.Log("Location is null, can't remove big");
                return;
            }
            if (l.Objects.TryGetValue(tile, out var obj))
            {
                if (obj.heldObject.Value is Object held && (obj.readyForHarvest.Value || obj is Cask))
                {
                    l.debris.Add(new Debris(held, tile * 64f + new Vector2(32f, 32f)));
                    obj.heldObject.Value = null;
                    obj.readyForHarvest.Value = false;
                    obj.MinutesUntilReady = -1;
                }
                obj.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile}", StardewModdingAPI.LogLevel.Warn);
            }
            if (l.Objects.TryGetValue(tile + new Vector2(1, 0), out obj))
            {
                obj.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile + new Vector2(1, 0)}", StardewModdingAPI.LogLevel.Warn);
            }
            if (l.Objects.TryGetValue(tile + new Vector2(0, 1), out obj))
            {
                obj.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile + new Vector2(0, 1)}, StardewModdingAPI.LogLevel.Warn");
            }
            if (l.Objects.TryGetValue(tile + new Vector2(1, 1), out obj))
            {
                obj.modData.Remove(bigKey);
            }
            else
            {
                SMonitor.Log($"Missing object at {l.Name} {tile + new Vector2(1, 1)}, StardewModdingAPI.LogLevel.Warn");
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

using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using System;
using System.Collections.Generic;
using System.Linq;
using Object = StardewValley.Object;

namespace ImmersiveSprinklersAndScarecrows
{
    public partial class ModEntry
    {
        public enum ObjectType
        {
            Sprinkler,
            Scarecrow,
            Torch,
            All,
            None
        }
        public static void SendMessage(string location, ObjectType which)
        {
            MyMessage message = new MyMessage(location, which.ToString());
            SHelper.Multiplayer.SendMessage(message, "UpdateImmersiveObjects", modIDs: new[] { context.ModManifest.UniqueID });
        }
        private static Object GetObjectCached(GameLocation l, int x, int y, ObjectType type)
        {
            return type switch
            {
                ObjectType.Sprinkler => GetSprinklerCached(l, x, y),
                ObjectType.Scarecrow => GetScarecrowCached(l, x, y),
                ObjectType.Torch => GetTorchCached(l, x, y),
                _ => null
            };
        }

        public static Object GetSprinklerCached(GameLocation l, int x, int y)
        {
            if (!sprinklerDict.TryGetValue(l, out var dict))
            {
                dict = new Dictionary<Vector2, Object>();
                sprinklerDict[l] = dict;
            }
            if(!dict.TryGetValue(new Vector2(x, y), out var obj))
            {
                obj = GetSprinkler(l, x, y);
                dict[new Vector2(x, y)] = obj;
            }
            return obj;
        }

        public static Object GetScarecrowCached(GameLocation l, int x, int y)
        {
            var ss = Environment.StackTrace;

            if (!scarecrowDict.TryGetValue(l, out var dict))
            {
                dict = new Dictionary<Vector2, Object>();
                scarecrowDict[l] = dict;
            }
            if (!dict.TryGetValue(new Vector2(x, y), out var obj))
            {
                obj = GetScarecrow(l, x, y);
                dict[new Vector2(x, y)] = obj;
            }
            return obj;
        }

        public static Object GetTorchCached(GameLocation l, int x, int y)
        {
            if (!torchDict.TryGetValue(l, out var dict))
            {
                dict = new Dictionary<Vector2, Object>();
                torchDict[l] = dict;
            }
            if (!dict.TryGetValue(new Vector2(x, y), out var obj))
            {
                obj = GetTorch(l, x, y);
                dict[new Vector2(x, y)] = obj;
            }
            return obj;
        }
        public static Object GetSprinkler(GameLocation l, int x, int y)
        {
            if (!TryGetData(l, x, y, ObjectType.Sprinkler, out var data))
                return null;
            if (ItemRegistry.Create(data.QualifiedItemId) is not Object obj)
                return null;
            obj.Location = l;
            obj.TileLocation = new Vector2(x, y);
            if (data.Enricher)
            {
                obj.heldObject.Value = new Object("913", 1);
                Chest chest = new Chest
                {
                    SpecialChestType = Chest.SpecialChestTypes.Enricher
                };
                if (data.Fertilizer != null)
                {
                    chest.addItem(new Object(data.Fertilizer, data.FertilizerStack));
                }
                obj.heldObject.Value.heldObject.Value = chest;
                if (data.Nozzle)
                {
                    obj.modData[nozzleKey] = "true";
                }
            }
            else if (data.Nozzle)
            {
                obj.heldObject.Value = new Object("915", 1);
            }
            foreach (var m in data.modData)
            {
                obj.modData[m.Key] = m.Value;
            }
            if (!sprinklerDict.TryGetValue(l, out var dict))
            {
                dict = new Dictionary<Vector2, Object>();
                sprinklerDict[l] = dict;
            }
            dict[new Vector2(x, y)] = obj;
            return obj;
        }
        public static Object GetScarecrow(GameLocation l, int x, int y)
        {
            if (!TryGetData(l, x, y, ObjectType.Scarecrow, out var data))
                return null;
            if (ItemRegistry.Create(data.QualifiedItemId) is not Object obj)
                return null;
            obj.Location = l;
            obj.TileLocation = new Vector2(x, y);
            if (data.Scared > 0)
            {
                obj.SpecialVariable = data.Scared;
            }
            if (data.Hat is not null)
            {
                obj.preservedParentSheetIndex.Value = data.Hat;
            }
            foreach (var m in data.modData)
            {
                obj.modData[m.Key] = m.Value;
            }
            if (!scarecrowDict.TryGetValue(l, out var dict))
            {
                dict = new Dictionary<Vector2, Object>();
                scarecrowDict[l] = dict;
            }
            dict[new Vector2(x, y)] = obj; 
            return obj;
        }
        public static Torch GetTorch(GameLocation l, int x, int y)
        {
            if (!TryGetData(l, x, y, ObjectType.Torch, out var data))
                return null;
            if (ItemRegistry.Create(data.QualifiedItemId) is not Torch obj)
                return null;
            obj.Location = l;
            obj.TileLocation = new Vector2(x, y);
            foreach (var m in data.modData)
            {
                obj.modData[m.Key] = m.Value;
            }
            obj.initializeLightSource(obj.TileLocation, false);
            if (!torchDict.TryGetValue(l, out var dict))
            {
                dict = new Dictionary<Vector2, Object>();
                torchDict[l] = dict;
            }
            dict[new Vector2(x, y)] = obj; 
            return obj;
        }

        public static Point GetMouseCornerTile()
        {
            var tile = Game1.currentCursorTile.ToPoint();
            var x = Game1.getMouseX() + Game1.viewport.X;
            var y = Game1.getMouseY() + Game1.viewport.Y;
            return GetCornerTile(tile, x, y);
        }

        public static Point GetCornerTile(Point tile, int x, int y)
        {
            if (x % 64 < 32)
            {
                if (y % 64 < 32)
                {
                    return tile + new Point(-1, -1);
                }
                else
                {
                    return tile + new Point(-1, 0);
                }
            }
            else
            {
                if (y % 64 < 32)
                {
                    return tile + new Point(0, -1);
                }
                else
                {
                    return tile + new Point(0, 0);
                }
            }
        }
        public static Object GetSprinklerAtMouse()
        {
            if (Game1.currentLocation == null)
                return null;

            Point tile = GetMouseCornerTile();

            return GetSprinklerCached(Game1.currentLocation, tile.X, tile.Y);
        }
        public static Object GetScarecrowAtMouse()
        {
            if (Game1.currentLocation == null)
                return null;

            Point tile = GetMouseCornerTile();

            return GetScarecrowCached(Game1.currentLocation, tile.X, tile.Y);
        }
        public static Object GetTorchAtMouse()
        {
            if (Game1.currentLocation == null)
                return null;

            Point tile = GetMouseCornerTile();

            return GetTorchCached(Game1.currentLocation, tile.X, tile.Y);
        }
        public static void PlaceObject(Object one, GameLocation location, int tileX, int tileY, ObjectType type)
        {
            one.Location = location;
            one.TileLocation = new(tileX, tileY);
            ImmersiveData data = GetImmersiveData(one, type);
            SetData(location, tileX, tileY, data, type);
            var dict = GetDict(type);
            if (!dict.TryGetValue(location, out var dict2))
            {
                dict2 = new Dictionary<Vector2, Object>();
                dict[location] = dict2;
            }
            dict2[new Vector2(tileX, tileY)] = one;
            SendMessage(location.NameOrUniqueName, type);
        }
        private static bool ReturnOrDropFirstItem(GameLocation location, int x, int y, Farmer who, bool v)
        {
            return ReturnOrDropTorch(location, x, y, who, true) || ReturnOrDropScarecrow(location, x, y, who, true) || ReturnOrDropSprinkler(location, x, y, who, true);
        }
        public static bool ReturnOrDropSprinkler(GameLocation l, int x, int y, Farmer who, bool drop)
        {
            var pos = new Vector2(x, y) * 64;
            Object sprinkler = GetSprinklerCached(l, x, y);
            if (sprinkler == null)
                return false;
            if (drop)
            {
                l.debris.Add(new Debris(sprinkler, pos));
                if (sprinkler.heldObject.Value != null)
                {
                    if (sprinkler.heldObject.Value.heldObject.Value is Chest chest && chest.Items.FirstOrDefault() is Item obj)
                    {
                        l.debris.Add(new Debris(obj, pos));
                    }
                    l.debris.Add(new Debris(sprinkler.heldObject.Value, pos));
                }
            }
            else
            {
                if (sprinkler.heldObject.Value != null)
                {
                    if (sprinkler.heldObject.Value.heldObject.Value is Chest chest && chest.Items.FirstOrDefault() is Item obj)
                    {
                        TryReturnObject(obj, who);
                    }
                    TryReturnObject(sprinkler.heldObject.Value, who);
                    if (sprinkler.modData.ContainsKey(nozzleKey))
                    {
                        TryReturnObject(ItemRegistry.Create("(O)915"), who);
                        sprinkler.modData.Remove(nozzleKey);
                    }
                }
                TryReturnObject(sprinkler, who);
            }
            SetData(l, x, y, null, ObjectType.Sprinkler);
            if (sprinklerDict.TryGetValue(l, out var dict))
            {
                dict.Remove(new Vector2(x, y));
            }
            SMonitor.Log($"{(drop ? "Dropped" : "Returned")} {sprinkler?.Name}");
            SendMessage(l.NameOrUniqueName, ObjectType.Sprinkler);
            return true;
        }


        public static bool ReturnOrDropScarecrow(GameLocation l, int x, int y, Farmer who, bool drop)
        {

            var pos = new Vector2(x, y) * 64;
            Object scarecrow = GetScarecrowCached(l, x, y);
            if (scarecrow == null)
                return false;
            if (drop)
            {
                l.debris.Add(new Debris(scarecrow, pos));
                if (scarecrow.preservedParentSheetIndex.Value != null)
                {
                    l.debris.Add(new Debris(new Hat(scarecrow.preservedParentSheetIndex.Value), pos));
                }
            }
            else
            {
                TryReturnObject(scarecrow, who);
                if (scarecrow.preservedParentSheetIndex.Value != null)
                {
                    TryReturnObject(new Hat(scarecrow.preservedParentSheetIndex.Value), who);
                }
            }
            SetData(l, x, y, null, ObjectType.Scarecrow);
            if (scarecrowDict.TryGetValue(l, out var dict))
            {
                dict.Remove(new Vector2(x, y));
            }
            SMonitor.Log($"{(drop ? "Dropped" : "Returned")} {scarecrow?.Name}");
            SendMessage(l.NameOrUniqueName, ObjectType.Scarecrow);
            return true;
        }
        public static bool ReturnOrDropTorch(GameLocation l, int x, int y, Farmer who, bool drop)
        {
            var tile = new Vector2(x, y);
            var pos =  tile * 64;
            Object torch = GetTorchCached(l, x, y);
            if (torch == null)
                return false;
            torch.performRemoveAction();
            if (drop)
            {
                l.debris.Add(new Debris(torch, pos));
            }
            else
            {
                TryReturnObject(torch, who);
            }
            SetData(l, x, y, null, ObjectType.Torch);
            if (torchDict.TryGetValue(l, out var dict))
            {
                dict.Remove(tile);
            }
            SMonitor.Log($"{(drop ? "Dropped" : "Returned")} {torch?.Name}");
            SendMessage(l.NameOrUniqueName, ObjectType.Torch);
            return true;
        }
        public static void TryReturnObject(Item obj, Farmer who)
        {
            if (obj is null)
                return;
            SMonitor.Log($"Trying to return {obj.Name}");
            if (!who.addItemToInventoryBool(obj))
            {
                who.currentLocation.debris.Add(new Debris(obj, who.Position));
            }
        }

        public static int GetSprinklerRadius(Object obj)
        {
            if (!Config.SprinklerRadii.TryGetValue(obj.ItemId, out int radius) && !Config.SprinklerRadii.TryGetValue(obj.Name, out radius))
                return obj.GetModifiedRadiusForSprinkler();
            if (obj.modData.ContainsKey(nozzleKey) || (obj.heldObject.Value != null && Utility.IsNormalObjectAtParentSheetIndex(obj.heldObject.Value, "915")))
            {
                radius++;
            }
            return radius;
        }

        public static HashSet<Vector2> GetSprinklerTiles(Vector2 tileLocation, int radius)
        {

            Vector2 start = tileLocation + new Vector2(-1, -1) * radius;
            HashSet<Vector2> list = new();
            var diameter = (radius + 1) * 2;
            for (int x = 0; x < diameter; x++)
            {
                for (int y = 0; y < diameter; y++)
                {
                    list.Add(start + new Vector2(x, y));
                }
            }
            return list;

        }
        public static HashSet<Vector2> GetScarecrowTiles(Vector2 tileLocation, int radius)
        {
            if(Config.ScarecrowRadius > 0)
            {
                radius = Config.ScarecrowRadius;
            }
            Vector2 start = tileLocation + new Vector2(-1, -1) * (radius - 2);
            Vector2 position = tileLocation + new Vector2(0.5f, 0.5f);
            HashSet<Vector2> list = new();
            var diameter = (radius - 1) * 2;
            for (int x = 0; x < diameter; x++)
            {
                for (int y = 0; y < diameter; y++)
                {
                    Vector2 tile = start + new Vector2(x, y);
                    if(Config.SquareScarecrowRange || Math.Ceiling(Vector2.Distance(position, tile)) <= radius)
                        list.Add(tile);
                }
            }
            return list;

        }
        public static bool IsScarecrowInRange(bool scarecrow, Farm f, Vector2 v)
        {
            if (!Config.EnableMod || scarecrow)
                return scarecrow;
            foreach (var obj in GetAsScarecrows(f))
            {
                if (obj is not null)
                {
                    var tiles = GetScarecrowTiles(obj.TileLocation, obj.GetRadiusForScarecrow());
                    if (tiles.Contains(v))
                    {
                        obj.SpecialVariable++;
                        SMonitor.Log($"Scarecrow at {obj.TileLocation} has scared {obj.SpecialVariable} crows");
                        return true;
                    }
                }
            }
            return false;
        }


        public static void ActivateSprinkler(GameLocation environment, Vector2 tileLocation, Object obj, bool delay)
        {
            if (Game1.player.team.SpecialOrderRuleActive("NO_SPRINKLER", null))
            {
                return;
            }
            int radius = GetSprinklerRadius(obj);
            if (radius < 0)
                return;

            obj.Location = environment;

            foreach (Vector2 tile in GetSprinklerTiles(tileLocation, radius))
            {
                obj.ApplySprinkler(tile);
                if (environment.objects.TryGetValue(tile, out var o) && o is IndoorPot)
                {
                    (o as IndoorPot).hoeDirt.Value.state.Value = 1;
                    o.showNextIndex.Value = true;
                }
            }
            ApplySprinklerAnimation(tileLocation, radius, environment, delay ? Game1.random.Next(1000) : 0);
        }
        public static void ApplySprinklerAnimation(Vector2 tileLocation, int radius, GameLocation location, int delay)
        {
            int id = (int)(tileLocation.X * 4000f + tileLocation.Y * 10);
            if (radius < 0 || location.getTemporarySpriteByID(id) is not null)
            {
                return;
            }
            var position = tileLocation * 64 + new Vector2(32, 16);
            float layerDepth = 1;
            if (radius == 0)
            {
                float rotation = 60 * MathHelper.Pi / 180;
                int a = 24;
                int b = 40;
                location.temporarySprites.Add(new TemporaryAnimatedSprite(29, position + new Vector2(a, -b), Color.White * 0.5f, 4, false, 60f, 100, -1, layerDepth, -1, 0)
                {
                    rotation = rotation,
                    delayBeforeAnimationStart = delay,
                    id = id
                });
                location.temporarySprites.Add(new TemporaryAnimatedSprite(29, position + new Vector2(b, a), Color.White * 0.5f, 4, false, 60f, 100, -1, layerDepth, -1, 0)
                {
                    rotation = 1.57079637f + rotation,
                    delayBeforeAnimationStart = delay,
                    id = id
                });
                location.temporarySprites.Add(new TemporaryAnimatedSprite(29, position + new Vector2(-a, b), Color.White * 0.5f, 4, false, 60f, 100, -1, layerDepth, -1, 0)
                {
                    rotation = 3.14159274f + rotation,
                    delayBeforeAnimationStart = delay,
                    id = id
                });
                location.temporarySprites.Add(new TemporaryAnimatedSprite(29, position + new Vector2(-b, -a), Color.White * 0.5f, 4, false, 60f, 100, -1, layerDepth, -1, 0)
                {
                    rotation = 4.712389f + rotation,
                    delayBeforeAnimationStart = delay,
                    id = id
                });
                return;
            }
            if (radius == 1)
            {
                location.temporarySprites.Add(new TemporaryAnimatedSprite("TileSheets\\animations", new Rectangle(0, 1984, 192, 192), 60f, 3, 100, position + new Vector2(-96f, -96f), false, false)
                {
                    color = Color.White * 0.4f,
                    delayBeforeAnimationStart = delay,
                    id = id,
                    layerDepth = layerDepth,
                    scale = 1.3f
                });
                return;
            }
            float scale = radius / 1.6f;
            location.temporarySprites.Add(new TemporaryAnimatedSprite("TileSheets\\animations", new Rectangle(0, 2176, 320, 320), 60f, 4, 100, position + new Vector2(32f, 32f) + new Vector2(-160f, -160f) * scale, false, false)
            {
                color = Color.White * 0.4f,
                delayBeforeAnimationStart = delay,
                id = id,
                layerDepth = layerDepth,
                scale = scale
            });
        }
        public static IEnumerable<Object> GetObjects(GameLocation l, ObjectType type)
        {
            if(l.modData.FieldDict.Any(p => p.Key.StartsWith(dataKey + ",")))
            {
                UpdateLocation(l);
            }
            var list = l.modData.FieldDict.Where(p => p.Key.StartsWith(dataPrefix + type.ToString() + ",")).Select(p => GetObjectCached(l, int.Parse(p.Key.Split(',')[1]), int.Parse(p.Key.Split(',')[2]), type)).Where(o => o is not null);
            return list;
        }

        public static void UpdateLocation(GameLocation l)
        {
            foreach(var kvp in l.modData.FieldDict.Where(p => p.Key.StartsWith(dataKey + ",")).ToArray())
            {
                int x = int.Parse(kvp.Key.Split(',')[1]);
                int y = int.Parse(kvp.Key.Split(',')[2]);
                var data = JsonConvert.DeserializeObject<ImmersiveData>(kvp.Value.Value);
                data.QualifiedItemId = (data.BigCraftable ? "(BC)" : "(O)") + data.ItemId;
                if (data.Sprinkler)
                {
                    SetData(l, x, y, data, ObjectType.Sprinkler);
                }
                else
                {
                    SetData(l, x, y, data, ObjectType.Scarecrow);
                }
            }
            l.modData.RemoveWhere(kvp => kvp.Key.StartsWith(dataKey + ","));
        }
        public static IEnumerable<Object> GetAsScarecrows(GameLocation l)
        {
            return GetObjects(l, ObjectType.Scarecrow).Concat(GetObjects(l, ObjectType.Sprinkler).Where(s => s.IsScarecrow()));
        }

        public static void SetAltTextureForObject(Object obj)
        {
            if (atApi is null)
                return;
            try
            {
                AccessTools.Method(atApi.GetType(), "SetTextureForObject").Invoke(atApi, new object[] { obj });
            }
            catch
            {
            }
        }

        public static Texture2D GetAltTextureForObject(Object obj, out Rectangle sourceRect)
        {
            sourceRect = new Rectangle();
            var inputParams = new object[] { obj, sourceRect };
            Texture2D result = (Texture2D)AccessTools.Method(atApi.GetType(), "GetTextureForObject").Invoke(atApi, inputParams);
            sourceRect = (Rectangle)inputParams[1];
            if (false && Config.Debug)
            {
                SMonitor.Log($"Alt Texture: Location: {obj.Location.Name}, {obj.TileLocation}, result:\n\n\tTexture: {result.Name}\n\tData{string.Join('|', obj.modData.Pairs.Select(p => p.Key + ":"+p.Value))}");
            }
            return result;
        }

        public static bool TryGetData(GameLocation l, int x, int y, ObjectType type, out ImmersiveData value)
        {
            value = null;
            if (l.modData.TryGetValue($"{dataPrefix}{type},{x},{y}", out var str) && !string.IsNullOrEmpty(str))
            {
                value = JsonConvert.DeserializeObject<ImmersiveData>(str) ?? new ImmersiveData();
                return true;
            }
            return false;
        }
        public static bool HasData(GameLocation l, int x, int y, ObjectType type)
        {
            return l.modData.ContainsKey($"{dataPrefix}{type},{x},{y}");
        }
        public static void SetData(GameLocation l, int x, int y, ImmersiveData value, ObjectType type)
        {
            if(value == null)
            {
                l.modData.Remove($"{dataPrefix}{type},{x},{y}");
            }
            else
            {
                l.modData[$"{dataPrefix}{type},{x},{y}"] = JsonConvert.SerializeObject(value);
            }
        }

        public static void OpenPaintMenu(Tool tool, Object obj)
        {
            atPosition = obj.TileLocation;
            Game1.currentLocation.Objects[new Vector2(-ridiculous, -ridiculous)] = obj;
            tool.beginUsing(Game1.currentLocation, -ridiculous * 64, -ridiculous * 64, Game1.player);
        }

        public static ImmersiveData GetImmersiveData(Object obj, ObjectType type)
        {

            ImmersiveData data = new ImmersiveData()
            {
                QualifiedItemId = obj.QualifiedItemId
            };
            if (type == ObjectType.Sprinkler)
            {
                if (obj.heldObject.Value is Object held)
                {
                    if (held.ItemId == "913")
                    {
                        data.Enricher = true;
                        if (held.heldObject.Value is Chest chest && chest.Items.Count > 0 && chest.Items[0] is Item item)
                        {
                            data.Fertilizer = item.ItemId;
                            data.FertilizerStack = item.Stack;
                        }
                    }
                    else if (held.ItemId == "915")
                    {
                        data.Nozzle = true;
                    }
                }
            }
            else if (type == ObjectType.Scarecrow)
            {
                data.Scared = obj.SpecialVariable;
                data.Hat = obj.preservedParentSheetIndex.Value;
            }

            if (atApi is not null)
            {
                SetAltTextureForObject(obj);
            }
            foreach (var kvp in obj.modData.Pairs)
            {
                data.modData.Add(kvp.Key, kvp.Value);
            }
            return data;
        }
        public static Dictionary<GameLocation, Dictionary<Vector2, Object>> GetDict(ObjectType type)
        {
            return type switch
            {
                ObjectType.Sprinkler => sprinklerDict,
                ObjectType.Scarecrow => scarecrowDict,
                ObjectType.Torch => torchDict,
                _ => null
            };
        }
        public static void StoreObj(Object obj)
        {
            if (obj.Location is null)
                return;
            var type = GetObjectType(obj);
            if (type == ObjectType.None)
                return;
            var data = GetImmersiveData(obj, type);
            obj.Location.modData[$"{dataPrefix}{type},{obj.TileLocation.X},{obj.TileLocation.Y}"] = JsonConvert.SerializeObject(data);
        }

        private static ObjectType GetObjectType(Object obj)
        {
            if (obj.IsSprinkler())
                return ObjectType.Sprinkler;
            if (obj.IsScarecrow())
                return ObjectType.Scarecrow;
            if (obj is Torch)
                return ObjectType.Torch;
            return ObjectType.None;
        }

        public static bool CheckForHoeDirt(GameLocation l, Vector2 tile)
        {
            if (!Config.RequireHoeDirt)
                return true;
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    if (!l.terrainFeatures.TryGetValue(tile + new Vector2(i, j), out var tf) || tf is not HoeDirt)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static void ReloadAllObjects()
        {
            foreach (var l in Game1.locations)
            {
                ReloadObjects(l);
            }
        }
        public static void ReloadObjects(GameLocation l)
        {
            ReloadSprinklers(l);
            ReloadScarecrows(l);
            ReloadTorches(l);
        }
        public static void ReloadSprinklers(GameLocation location)
        {
            if (sprinklerDict.TryGetValue(location, out var dict))
            {
                dict.Clear();
            }
            else
            {
                dict = new();
                sprinklerDict[location] = dict;
            }
            var sp = GetObjects(location, ObjectType.Sprinkler);
            var count = sp.Count();

        }
        public static void ReloadScarecrows(GameLocation location)
        {
            if (scarecrowDict.TryGetValue(location, out var dict))
            {
                dict.Clear();
            }
            else
            {
                dict = new();
                scarecrowDict[location] = dict;
            }
            var sc = GetObjects(location, ObjectType.Scarecrow);
            var count = sc.Count();
        }
        public static void ReloadTorches(GameLocation location)
        {
            if (torchDict.TryGetValue(location, out var dict))
            {
                dict.Clear();
            }
            else
            {
                dict = new();
                torchDict[location] = dict;
            }
            var t = GetObjects(location, ObjectType.Torch);
            var count = t.Count();
        }
        private static bool CanBeImmersive(Item item)
        {
            return item is Object obj && (obj.IsSprinkler() || obj.IsScarecrow() || obj is Torch);
        }
        private static bool IsWithinTileWithLeeway(Vector2 mouseTile)
        {
            return Vector2.Distance(Game1.player.StandingPixel.ToVector2(), mouseTile * 64f + new Vector2(64, 64)) < 128;
        }

        public static void ShowRange(SpriteBatch spriteBatch, bool sp, bool sc, HashSet<Vector2> sprinklerTiles, HashSet<Vector2> scarecrowTiles)
        {
            if (sp)
            {
                foreach (var obj in GetObjects(Game1.currentLocation, ObjectType.Sprinkler))
                {
                    if (obj is null)
                        continue;
                    foreach (var t in GetSprinklerTiles(obj.TileLocation, GetSprinklerRadius(obj)))
                    {
                        sprinklerTiles.Add(t);
                    }
                }

            }
            if (sc)
            {
                foreach (var obj in GetAsScarecrows(Game1.currentLocation))
                {
                    if (obj is null)
                        continue;
                    foreach (var t in GetScarecrowTiles(obj.TileLocation, obj.GetRadiusForScarecrow()))
                    {
                        scarecrowTiles.Add(t);
                    }
                }
            }
            foreach (var tile in sprinklerTiles)
            {
                spriteBatch.Draw(Game1.mouseCursors, Game1.GlobalToLocal(new Vector2((float)((int)tile.X * 64), (float)((int)tile.Y * 64))), new Rectangle?(new Rectangle(194, 388, 16, 16)), (scarecrowTiles.Contains(tile) ? Config.BothRangeTint : Config.SprinklerRangeTint) * Config.RangeAlpha, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0.01f);
            }
            foreach (var tile in scarecrowTiles)
            {
                if (sprinklerTiles.Contains(tile))
                    continue;
                spriteBatch.Draw(Game1.mouseCursors, Game1.GlobalToLocal(new Vector2((float)((int)tile.X * 64), (float)((int)tile.Y * 64))), new Rectangle?(new Rectangle(194, 388, 16, 16)), Config.ScarecrowRangeTint * Config.RangeAlpha, 0f, Vector2.Zero, 4f, SpriteEffects.None, 0.01f);
            }
        }

        private static bool CanPlace(Object obj)
        {
            return (Config.EnableSprinklers && obj.IsSprinkler()) || (Config.EnableScarecrows && obj.IsScarecrow()) || (Config.EnableTorches && obj is Torch);

        }
    }
}
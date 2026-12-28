using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.GameData.FarmAnimals;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using xTile.Dimensions;
using Object = StardewValley.Object;

namespace AdvancedAutoGrabber
{
	public partial class ModEntry
    {

        public static void RegisterLocationTriggers(GameLocation location)
        {
            location.Animals.OnValueAdded -= Animals_OnValueAdded;
            location.Animals.OnValueAdded += Animals_OnValueAdded;
        }


        public static void Animals_OnValueAdded(long key, FarmAnimal a)
        {
            if (a?.currentProduce.Value == null || a.currentLocation is null || !a.isAdult() || a.GetHarvestType() is null || a.GetHarvestType().GetValueOrDefault() == FarmAnimalHarvestType.DigUp)
                return;
            foreach (var o in a.currentLocation.Objects.Values)
            {
                if (o?.QualifiedItemId == "(BC)165")
                {
                    TriggerAutoGrabber(o);
                }
            }
        }

        public static void TriggerAutoGrabber(Object grabber)
        {
            if (grabber.heldObject.Value is Chest gchest)
            {
                foreach (var animal in grabber.Location.Animals.Values.Concat(Config.GrabFromBuildings ? grabber.Location.buildings.Where(b => b.indoors.Value is AnimalHouse).SelectMany(b => b.indoors.Value.animals.Values) : new List<FarmAnimal>()).Where(a => a.currentProduce.Value != null && a.isAdult() && a.GetHarvestType().GetValueOrDefault() != FarmAnimalHarvestType.DigUp && (Config.GrabRange < 0 || Vector2.Distance(a.Tile, grabber.TileLocation) <= Config.GrabRange)))
                {
                    TryGrab(animal, grabber, gchest);
                }
                foreach (var kvp in grabber.Location.Objects.Pairs.Concat(Config.GrabFromBuildings ? grabber.Location.buildings.Where(b => b.indoors.Value is AnimalHouse).SelectMany(b => b.indoors.Value.Objects.Pairs) : new List<KeyValuePair<Vector2, Object>>()).Where(kvp => kvp.Value is Object obj && obj.HasTypeObject() && Game1.farmAnimalData.Values.Any(d => d.ProduceItemIds?.Any(i => i.ItemId == obj.ItemId) == true || d.DeluxeProduceItemIds?.Any(i => i.ItemId == obj.ItemId) == true)))
                {
                    bool grab = TryGrab(kvp.Value, grabber, gchest);
                    if (grab)
                    {
                        kvp.Value.Location.Objects.Remove(kvp.Key);
                    }
                }
                if (Config.SendToChests)
                {
                    SendToChests(grabber, gchest);
                }
            }
        }

        private static void SendToChests(Object grabber, Chest gchest)
        {
            for (int i = gchest.Items.Count - 1; i >= 0; i--)
            {
                var item = gchest.Items[i];
                if (item is not Object obj)
                    continue;
                var chests = grabber.Location.Objects.Values.OfType<Chest>().Where(c => Config.ChestRange <= 0 || Vector2.Distance(c.TileLocation, grabber.TileLocation) <= Config.ChestRange).ToList();
                if (Config.IncludeBuildingChests)
                {
                    foreach(var b in grabber.Location.buildings)
                    {
                        if (!b.HasIndoors() || (Config.ChestRange > 0 && Vector2.Distance(grabber.TileLocation, b.GetBoundingBox().Center.ToVector2() / 64) > Config.ChestRange))
                            continue;
                        chests.AddRange(b.GetIndoors().Objects.Values.OfType<Chest>());
                    }
                }
                foreach (var chest in chests)
                {
                    if (chest.playerChest.Value && CanSendToThisChest(chest, obj) && chest.addItem(obj) == null)
                    {
                        gchest.GetItemsForPlayer().Remove(obj);
                    }
                }
            }
        }

        private static bool CanSendToThisChest(Chest chest, Object obj)
        {
            if (!Config.SendToChestsExisting)
            {
                return true;
            }
            foreach(var item in chest.Items)
            {
                if (IsSameAnimal(obj.ItemId, item?.ItemId))
                    return true;
            }
            return false;
        }

        public static bool TryGrab(FarmAnimal animal, Object grabber, Chest chest)
        {
            Object produce = ItemRegistry.Create<Object>("(O)" + animal.currentProduce.Value, 1, 0, false);
            produce.CanBeSetDown = false;
            produce.Quality = animal.produceQuality.Value;
            if (animal.hasEatenAnimalCracker.Value)
            {
                produce.Stack = 2;
            }
            if ((!grabber.modData.TryGetValue(limitKey, out var itemId) || IsSameAnimal(produce.ItemId, itemId)) && chest.addItem(produce) == null)
            {
                animal.HandleStatsOnProduceCollected(produce, (uint)produce.Stack);
                animal.currentProduce.Value = null;
                animal.ReloadTextureIfNeeded(false);
                grabber.showNextIndex.Value = true;
                SMonitor.Log($"Auto-grabbed {produce.Name} at {grabber.TileLocation} from {animal.displayName} at {animal.Tile}");
                return true;
            }
            return false;
        }

        public static bool TryGrab(Object produce, Object grabber, Chest chest)
        {
            Random r = Utility.CreateDaySaveRandom(produce.TileLocation.X, produce.TileLocation.Y * 777f, 0.0);
            produce.Quality = produce.Location.GetHarvestSpawnedObjectQuality(Game1.MasterPlayer, produce.isForage(), produce.TileLocation, r);

            bool grabbed = produce.HasTypeObject() && (!grabber.modData.TryGetValue(limitKey, out var itemId) || IsSameAnimal(produce.ItemId, itemId)) && chest.addItem(produce) == null;
            if (grabbed)
            {
                SMonitor.Log($"Auto-grabbed {produce.Name} at {grabber.TileLocation}");
            }
            return grabbed;
        }

        public static bool IsSameAnimal(string produceId, string itemId)
        {
            return produceId is not null && itemId is not null && Game1.farmAnimalData.Values.Any(d => (d.ProduceItemIds?.Any(p => p.ItemId == produceId) == true || d.DeluxeProduceItemIds?.Any(p => p.ItemId == produceId) == true) && (d.ProduceItemIds?.Any(p => p.ItemId == itemId) == true || d.DeluxeProduceItemIds?.Any(p => p.ItemId == itemId) == true));
        }

    }
}

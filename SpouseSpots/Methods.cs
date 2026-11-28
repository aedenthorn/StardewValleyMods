using HarmonyLib;
using StardewValley;
using StardewValley.Locations;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SpouseSpots
{
    public partial class ModEntry
    {
        public static bool SetRandomSpot(NPC npc, FarmHouse fh, bool dialogue = true, bool animation = true)
        {
            if (npc is null || npc.currentLocation != fh)
                return false;
            KeyValuePair<string, SpotData> kvp = GetRandomSpot(npc.Name, fh);
            if (kvp.Key is null || kvp.Value == null)
                return false;
            var d = kvp.Value;
            DoSpot(fh, npc, d, dialogue, animation);
            return true;
        }

        public static void DoSpot(FarmHouse fh, NPC npc, SpotData d, bool dialogue, bool animation)
        {
            npc.Sprite.StopAnimation();
            npc.isSleeping.Value = false;
            AccessTools.Field(typeof(NPC), "isPlayingSleepingAnimation").SetValue(npc, false);
            npc.setTilePosition(d.Tile);
            npc.faceDirection(d.Facing);
            if (dialogue)
            {
                var dkey = d.Dialogue ?? d.Dialogues?[Game1.random.Next(d.Dialogues.Count)];
                if(dkey is not null)
                {
                    npc.currentMarriageDialogue.Clear();
                    npc.addMarriageDialogue("MarriageDialogue", dkey, false, Array.Empty<string>());
                }
            }
            if (animation)
            {
                var akey = d.Animation ?? d.Animations?[Game1.random.Next(d.Animations.Count)];
                if (akey is not null)
                {
                    npc.endOfRouteBehaviorName.Value = akey;
                    AccessTools.Method(typeof(NPC), "loadEndOfRouteBehavior").Invoke(npc, new object[] { akey });
                    AccessTools.Method(typeof(NPC), "doAnimationAtEndOfScheduleRoute").Invoke(npc, new object[] { npc, fh });
                }
            }
            if (d.StayTime > 0)
            {
                npc.modData[stayKey] = (Game1.timeOfDay + d.StayTime).ToString();
            }
        }

        private static void DoBehaviour(Character c, GameLocation location)
        {
            if (!Config.ModEnabled || !c.modData.TryGetValue(spotKey, out var key) || c is not NPC npc)
                return;
            c.modData.Remove(spotKey);
            var d = GetSpotFromName(npc, key);
            DoSpot(location as FarmHouse, npc, d, true, true);
        }
        public static SpotData GetSpotFromName(NPC npc, string str)
        {
            if (!Config.Spots.TryGetValue(npc.Name, out var dict) || !dict.TryGetValue(str, out var d))
            {
                if (!SpotDict.TryGetValue(npc.Name, out dict) || !dict.TryGetValue(str, out d))
                    return null;
            }
            return d;
        }

        public static KeyValuePair<string, SpotData> GetRandomSpot(string name, FarmHouse fh)
        {
            List<KeyValuePair<string, SpotData>> list = new();
            if (Config.Spots.TryGetValue(name, out var dict))
            {
                list.AddRange(GetPossible(name, fh, dict));
            }
            if (SpotDict.TryGetValue(name, out dict))
            {
                list.AddRange(GetPossible(name, fh, dict));
            }
            if (list.Any())
            {
                KeyValuePair<string, SpotData> kvp = GetRandomSpot(list);
                if (kvp.Key != null)
                    return kvp;
            }
            return new KeyValuePair<string, SpotData>(null, null);
        }

        private static IEnumerable<KeyValuePair<string, SpotData>> GetPossible(string name, FarmHouse fh, Dictionary<string, SpotData> dict)
        {
            return dict.Where(kvp => kvp.Value.StartTime <= Game1.timeOfDay && kvp.Value.EndTime > Game1.timeOfDay && kvp.Value.MinFarmHouseLevel <= fh.upgradeLevel && kvp.Value.MaxFarmHouseLevel >= fh.upgradeLevel && fh.CanItemBePlacedHere(kvp.Value.Tile.ToVector2(), false, CollisionMask.All, ~CollisionMask.Objects, false, false));
        }

        private static KeyValuePair<string, SpotData> GetRandomSpot(IEnumerable<KeyValuePair<string, SpotData>> poss)
        {
            int totalWeight = poss.Sum(d => d.Value.Weight);
            int roll = Game1.random.Next(totalWeight);
            int addWeight = 0;
            foreach (var kvp in poss)
            {
                addWeight += kvp.Value.Weight;
                if (addWeight > roll)
                {

                    return kvp;
                }
            }
            return new KeyValuePair<string, SpotData>(null, null);
        }
        private static double CheckWandering(double value)
        {
            if (!Config.ModEnabled || !Config.PreventWandering)
                return value;
            return -1.0;
        }
    }
}
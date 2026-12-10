
using Microsoft.Xna.Framework;

namespace Incursions
{
    public class IncursionData
    { 
        public enum IncursionType
        {
            Kill,
            Mine,
            Gather,
            Survive
        }
        public LocationChoice[] Locations;
        public MonsterChoice[] Spawns;
        public LootChoice[] Loot;
        public ObjectChoice[] Objects;
        public IncursionType ObjectiveType;
        public string ObjectiveTarget;
        public int ObjectiveAmount;
    }
    public class BaseChoice
    {
        public float Chance = 1;
        public float Weight = 0;
    }
    public class LocationChoice : BaseChoice
    {
        public LocationChoice[] SubChoices;
        public string Name;
        public Point Tile;
    }
    public class ObjectChoice : BaseChoice
    {
        public ObjectChoice[] SubChoices;
        public string QualifiedItemId;
        public Vector2[] Tiles;
        public int Count;
    }

    public class LootChoice : BaseChoice
    {
        public LootChoice[] SubChoices;
        public string QualifiedItemId;
        public int Quality;
        public int Count;
    }

    public class MonsterChoice : BaseChoice
    {
        public MonsterChoice[] SubChoices;
        public string Type;
        public int Count;
    }
}
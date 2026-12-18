using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace InventoryIndicators
{
	public class ModConfig
	{
		public bool ModEnabled { get; set; } = true;
		public bool ShowOnlyInMenu { get; set; } = true;
		public bool ShowFavorites { get; set; } = true;
        public bool ShowUniversalFavorites { get; set; } = true;
		public bool ShowUngiftedFavorites { get; set; } = false;
		public Vector2 FavoritesPos { get; set; } = new(-2,-2);
		public bool ShowUnshippedAlways { get; set; } = false;
		public bool ShowUnshippedShipping { get; set; } = true;
        public bool ShowBundleItems { get; set; } = true;
        public Vector2 BundleItemsPos { get; set; } = new(34, -2);
        public bool ShowMuseumItems { get; set; } = true;
        public Vector2 MuseumItemsPos { get; set; } = new(34, -2);
        public bool ShowPlantableSeeds { get; set; } = true;
		public float PlantableOpacity { get; set; } = 1f;
        public Vector2 PlantableSeedsPos { get; set; } = new(-2, 34);
        public int OutlineWidth { get; set; } = 4;
		public Color JunimoColor { get; set; } = new Color(0, 1f, 0, 1f);
		public Dictionary<string, Color> Colors { get; set; } = new Dictionary<string, Color>();
	}
}

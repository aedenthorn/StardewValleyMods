using HarmonyLib;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;

namespace WeaponsIgnoreGrass
{
	public partial class ModEntry
    {
        [HarmonyPatch(typeof(Grass), nameof(Grass.performToolAction))]
		public class Grass_performToolAction_Patch
		{
			public static bool Prefix(Tool t, int explosion)
			{
                if (!Config.ModEnabled || explosion > 0 || t is not MeleeWeapon w || !((Config.WeaponsIgnoreGrass && !w.isScythe()) || (Config.ScythesIgnoreGrass && w.isScythe())))
                    return true;
                return false;
            }
		}
        [HarmonyPatch(typeof(Tree), nameof(Tree.performToolAction))]
		public class Tree_performToolAction_Patch
        {
			public static bool Prefix(Tool t, int explosion)
			{
				if (!Config.ModEnabled || explosion > 0 || t is not MeleeWeapon w || !((Config.WeaponsIgnoreTrees && !w.isScythe()) || (Config.ScythesIgnoreTrees && w.isScythe())))
					return true;
                return false;
            }
        }
	}
}

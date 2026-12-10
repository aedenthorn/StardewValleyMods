using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using Object = StardewValley.Object;

namespace Incursions
{
    public partial class ModEntry
    {


        [HarmonyPatch(typeof(Object), nameof(Object.checkForAction))]
        public class Object_checkForAction_Patch
        {
            public static bool Prefix(Object __instance, Farmer who, bool justCheckingForActivity, ref bool __result)
            {
                if (!Config.ModEnabled || __instance.QualifiedItemId != "(BC)29")
                    return true;
                __result = true;
                if(justCheckingForActivity)
                    return false;
                Point tile;
                if (__instance.modData.TryGetValue(incursionKey, out string incursionId) && __instance.modData.TryGetValue(locationKey, out string location) && __instance.modData.TryGetValue(tileKey, out string tileString))
                {

                    if (!IncursionDict.ContainsKey(incursionId))
                    {
                        (location, tile) = NewIncursion(__instance);
                    }
                    else 
                    {
                        var xy = tileString.Split(',');
                        tile = new Point(int.Parse(xy[0]), int.Parse(xy[1]));
                    }
                }
                else
                {
                    (location, tile) = NewIncursion(__instance);
                }
                if(Game1.getLocationFromName(location) is GameLocation l)
                {
                    var obj = ItemRegistry.Create<Object>("(BC)" + returnPortalId);
                    obj.modData[locationKey] = Game1.currentLocation.Name;
                    obj.modData[tileKey] = who.Tile.X + "," + who.Tile.Y;
                    l.setObject(tile.ToVector2() + new Vector2(0, -1), obj);
                    Game1.warpFarmer(location, tile.X, tile.Y, false);
                }
                return false;
            }

        }
    }
}
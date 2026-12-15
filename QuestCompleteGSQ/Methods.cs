using Netcode;
using StardewValley;
using StardewValley.GameData;
using StardewValley.Internal;
using System;
using System.Collections.Generic;

namespace QuestCompleteGSQ
{
    public partial class ModEntry
    {

        private static void IncrementCount(string id)
        {
            var key = countPrefix + id;
            int count = Game1.player.modData.TryGetValue(key, out string countString) ? int.Parse(countString) : 0;
            count++;
            Game1.player.modData[key] = count.ToString();
        }
    }
}
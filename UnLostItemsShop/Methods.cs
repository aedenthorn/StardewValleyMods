using StardewValley;
using StardewValley.GameData;
using StardewValley.Internal;
using System;
using System.Collections.Generic;

namespace UnLostItemsShop
{
    public partial class ModEntry
    {
        private IEnumerable<ItemQueryResult> UNLOST_UNIQUE_ITEMS(string key, string arguments, ItemQueryContext context, bool avoidRepeat, HashSet<string> avoidItemIds, Action<string, string> logError)
        {
            List<ItemQueryResult> items = new List<ItemQueryResult>();
            foreach (LostItem entry in DataLoader.LostItemsShop(Game1.content))
            {
                var item = ItemRegistry.Create(entry.ItemId, 1, 0, false);
                if (item != null && item.Stack > 0)
                {
                    items.Add(new ItemQueryResult(item)
                    {
                        OverrideStackSize = new int?(item.Stack),
                        SyncStacksWith = item
                    });
                }
            }
            return items;
        }

        private static bool ShowShop(bool value)
        {
            return Config.ModEnabled ? true : value;
        }
    }
}
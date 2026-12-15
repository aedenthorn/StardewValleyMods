using StardewValley;
using StardewValley.Inventories;
using StardewValley.Menus;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Object = StardewValley.Object;

namespace BundlesFromChests
{
    public partial class ModEntry
    {
        private static string GetName(Object o)
        {
            if (!o.modData.TryGetValue(chestsAnywhereNameKey, out var name))
            {
                name = $"{o.Location.Name} ({o.TileLocation.X},{o.TileLocation.Y})";
            }
            return name;
        }

        private static void SetCurrentInventory(JunimoNoteMenu menu, Inventory inv)
        {
            inv ??= Game1.player.Items;

            int offset = inv.Count > 36 ? ((int)Math.Ceiling(inv.Count / 6f) - 6 ) * 72 : 0;
            var im = new InventoryMenu(menu.xPositionOnScreen + 128 - offset, menu.yPositionOnScreen + 140, false, inv, new InventoryMenu.highlightThisItem(menu.HighlightObjects), Math.Max(6, inv.Count), 6, 8, 8, false);

            menu.inventory = im;
        }

        private static int FixCols(int cols, InventoryMenu menu)
        {
            if (!Config.ModEnabled || Game1.activeClickableMenu is not JunimoNoteMenu || menu.capacity == cols * menu.rows)
                return cols;
            return (int)Math.Ceiling(menu.capacity / (float)menu.rows);
        }
    }
}
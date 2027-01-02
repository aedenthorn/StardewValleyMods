using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Inventories;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using Object = StardewValley.Object;

namespace AdvancedHoppers
{
    public partial class ModEntry
    {

        private static Texture2D GetHopperTexture(ParsedItemData data, Chest chest)
        {
            if (!Config.ModEnabled || chest.QualifiedItemId != "(BC)275" || !chest.modData.TryGetValue(rotateKey, out var r) || r == "0")
                return data.GetTexture();
            return r switch
            {
                "1" => LeftTexture,
                "2" => UpTexture,
                "3" => RightTexture,
                _ => data.GetTexture()
            };
        }

        private static Vector2 GetOffsetVector(Vector2 vector, Chest chest)
        {
            if (!Config.ModEnabled || chest.QualifiedItemId != "(BC)275")
                return vector;
            if (chest.modData.ContainsKey(reverseKey))
                return -Vector2.One;
            if (!chest.modData.TryGetValue(rotateKey, out var r) || r == "0")
                return vector;
            return r switch
            {
                "1" => new(vector.X - 1, vector.Y - 1),
                "2" => new(vector.X, vector.Y - 2),
                "3" => new(vector.X + 1, vector.Y - 1),
                _ => vector
            };
        }
        private static int GetDirection(Chest chest)
        {
            if (!chest.modData.TryGetValue(rotateKey, out string r))
                return 0;
            if(!int.TryParse(r ?? "0", out var i))
                return 0;
            return i;
        }
        private static bool RightDirection(Chest chest, int i)
        {
            if (!chest.modData.TryGetValue(rotateKey, out string r) && i != 0)
                return false;
            return int.Parse(r ?? "0") == i;
        }

        private static void TryCraftRecipe(GameLocation location, Object station, string name, int minutes)
        {
            var x = Environment.StackTrace;
            var tile = station.TileLocation;
            try
            {
                for (; ; )
                {
                    List<Chest> reverse = new();
                    List<Chest> input = new();
                    for (int i = 0; i < 4; i++)
                    {
                        var v = OffsetsToHopper[i];
                        if (location.objects.TryGetValue(tile + v, out var fromObj) && fromObj is Chest chest && chest.specialChestType.Value == Chest.SpecialChestTypes.AutoLoader)
                        {
                            if (chest.modData.ContainsKey(reverseKey))
                            {
                                reverse.Add(chest);
                            }
                            else
                            {
                                input.Add(chest);
                            }
                        }
                    }
                    if (!reverse.Any())
                        return;
                    var recipe = new CraftingRecipe(name);
                    Item crafted = recipe.createItem();
                    var emptySlots = reverse.Where(c => c.Items.Count < c.GetActualCapacity() || c.Items.Any(i => i == null));
                    var stackingSlots = reverse.Where(c => c.Items.Any(i => i.canStackWith(crafted) == true && i.Stack < i.maximumStackSize()));
                    if (!emptySlots.Any() && !stackingSlots.Any())
                        return;
                    var outchest = emptySlots.Any() ? emptySlots.First() : stackingSlots.First();
                    int elapsed = 0;
                    if (Config.CraftMinutes > 0 && station.modData.TryGetValue(timerKey, out var m) && int.TryParse(m, out elapsed))
                    {
                        if (elapsed + minutes < Config.CraftMinutes)
                        {
                            station.modData[timerKey] = (elapsed + minutes).ToString();
                        }
                        else
                        {
                            outchest.addItem(crafted);
                            station.modData.Remove(timerKey);
                        }
                        return;
                    }
                    else
                    {
                        foreach (KeyValuePair<string, int> pair in recipe.recipeList)
                        {
                            int ingredient_count = 0;
                            string itemId = pair.Key;
                            int required_count = pair.Value;
                            if (!itemId.StartsWith("(") && !itemId.StartsWith("-"))
                            {
                                itemId = "(O)" + itemId;
                            }
                            foreach (var c in input)
                            {
                                for (int i = c.Items.Count - 1; i >= 0; i--)
                                {
                                    Object obj = c.Items[i] as Object;
                                    if (obj != null && (obj.QualifiedItemId == itemId || obj.Category.ToString() == itemId || CraftingRecipe.isThereSpecialIngredientRule(obj, itemId)))
                                    {
                                        ingredient_count += obj.Stack;
                                        if (ingredient_count >= required_count)
                                            break;
                                    }
                                }
                            }
                            if (ingredient_count < required_count)
                                return;
                        }
                        foreach (KeyValuePair<string, int> pair in recipe.recipeList)
                        {
                            string itemId = pair.Key;
                            int required_count = pair.Value;
                            for (int c = 0; c < input.Count; c++)
                            {
                                IInventory items = input[c].Items;
                                if (items != null)
                                {
                                    bool removedItem = false;
                                    for (int j = items.Count - 1; j >= 0; j--)
                                    {
                                        if (CraftingRecipe.ItemMatchesForCrafting(items[j], itemId))
                                        {
                                            int removed_count = Math.Min(required_count, items[j].Stack);
                                            required_count -= removed_count;
                                            items[j] = items[j].ConsumeStack(removed_count);
                                            if (items[j] == null)
                                            {
                                                removedItem = true;
                                            }
                                            if (required_count <= 0)
                                            {
                                                break;
                                            }
                                        }
                                    }
                                    if (removedItem)
                                    {
                                        items.RemoveEmptySlots();
                                    }
                                    if (required_count <= 0)
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        if (Config.CraftMinutes > 0)
                        {
                            station.modData[timerKey] = minutes.ToString();
                            return;
                        }
                        else
                        {
                            outchest.addItem(crafted);
                        }
                    }
                }
            }
            catch { }
        }
    }
}
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.ItemTypeDefinitions;
using StardewValley.Locations;
using StardewValley.Objects;
using System;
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
            if (!Config.ModEnabled || chest.QualifiedItemId != "(BC)275" || !chest.modData.TryGetValue(rotateKey, out var r) || r == "0")
                return vector;
            return r switch
            {
                "1" => new(vector.X - 1, vector.Y - 1),
                "2" => new(vector.X, vector.Y - 2),
                "3" => new(vector.X + 1, vector.Y - 1),
                _ => vector
            };
        }
    }
}
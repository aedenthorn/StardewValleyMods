using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace FishTankCapacity
{
    public class DrawData
    {
        internal Vector2 pos;
        internal float layer;
        internal float scale;
        internal Texture2D texture;
        internal Rectangle source;
        internal bool raw;
        internal Item item;
        internal Vector2 rawPos;
    }
}
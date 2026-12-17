using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace InventoryIndicators
{
    public class IndicatorData
    {
        public Color color;
        public bool universalLove;
        public bool bundle;
        public bool unshipped;
        public bool seed;
        public bool museum;
        public List<Texture2D> lovePortraits;
        public string hoverText;
    }
}
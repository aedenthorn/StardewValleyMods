using Microsoft.Xna.Framework;
using StardewModdingAPI;
using System.Collections.Generic;

namespace CompareWithEquipped
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool ShowForClothes { get; set; } = false;
        public SButton ModKey { get; set; } = SButton.None;
        public SButton AltKey { get; set; } = SButton.LeftShift;
    }
}

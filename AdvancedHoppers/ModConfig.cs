using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;

namespace AdvancedHoppers
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public bool MessageWhenFull { get; set; } = true;
        public int CraftMinutes { get; set; } = 10;
        public KeybindList RotateKey { get; set; } = new(SButton.R);
        public KeybindList ReverseKey { get; set; }
        public SButton ReverseModKey { get; set; } = SButton.LeftShift;
        public SButton CraftModKey { get; set; } = SButton.LeftAlt;
        public Color ReverseTint { get; set; } = new Color(200, 200, 100);
    }
}

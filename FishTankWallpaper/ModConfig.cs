using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using System.Collections.Generic;

namespace FishTankWallpaper
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public SButton ModifierKey { get; set; } = SButton.LeftShift;
        public KeybindList MoveUpKey { get; set; } = new();
        public KeybindList MoveDownKey { get; set; } = new();
    }
}

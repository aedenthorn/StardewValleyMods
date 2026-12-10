using Microsoft.Xna.Framework;
using StardewModdingAPI;
using System.Collections.Generic;

namespace ThrowableBombs
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public int MaxDistance { get; set; } = 8;
        public int StaminaCost { get; set; } = 0;
        public bool UseGamePadLeftStick { get; set; } = false;
        public bool UseGamePadRightStick { get; set; } = false;
    }
}

using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using System.Collections.Generic;

namespace FishTankCapacity
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public int RandomShiftPixels { get; set; } = 4;
        public int MinPixelDistance { get; set; } = 8;
        public bool UnlimitedCapacity { get; set; } = true;
        public SButton ModKey { get; set; } = SButton.LeftShift;
        public SButton LeftKey { get; set; } = SButton.NumPad4;
        public SButton UpKey { get; set; } = SButton.NumPad8;
        public SButton RightKey { get; set; } = SButton.NumPad6;
        public SButton DownKey { get; set; } = SButton.NumPad2;
        public KeybindList LockKey { get; set; } = new(SButton.L);
        public float CapacityMultiplier { get; set; } = 1;
        public Dictionary<string, int> CustomCapacities { get; set; } = new() { { "PutAquariumItemIdHere", 42 } };
    }
}

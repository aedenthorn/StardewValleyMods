using StardewModdingAPI;
using StardewModdingAPI.Utilities;

namespace AdvancedHoppers
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public KeybindList RotateKey { get; set; } = new(SButton.R);
    }
}

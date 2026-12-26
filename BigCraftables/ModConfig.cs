using StardewModdingAPI;
using StardewModdingAPI.Utilities;

namespace BigCraftables
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public int BigMult { get; set; } = 4;
        public KeybindList RefreshButton { get; set; } = new(new Keybind(SButton.LeftShift, SButton.R));
    }
}

using StardewModdingAPI;
using StardewModdingAPI.Utilities;

namespace BigCraftables
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public KeybindList RefreshButton { get; set; } = new(new Keybind(SButton.LeftShift, SButton.R));
    }
}

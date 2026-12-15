using StardewModdingAPI;

namespace BundlesFromChests
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool ModKeyDisables { get; set; } = true;
        public SButton ModKey { get; set; } = SButton.LeftShift;
    }
}

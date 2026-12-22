using StardewModdingAPI;

namespace PalmTreesOnBeachFarm
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool ModKeyDisables { get; set; } = true;
        public SButton PrevButton { get; set; } = SButton.W;
        public SButton NextButton { get; set; } = SButton.S;
    }
}

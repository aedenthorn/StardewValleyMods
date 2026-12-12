using Microsoft.Xna.Framework;
using StardewModdingAPI;
using System.Collections.Generic;

namespace TailorMenuTweaks
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool ShowGenderSwitch { get; set; } = true;
        public bool ShowMultipleResults { get; set; } = true;
        public bool ShowUntailoredResults { get; set; } = true;
        public bool PickCurrentResult { get; set; } = true;
        public int MultipleResultsRate { get; set; } = 120;
    }
}

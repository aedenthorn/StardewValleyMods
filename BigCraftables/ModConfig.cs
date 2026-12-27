using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using System.Collections.Generic;

namespace BigCraftables
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public bool AutoBig { get; set; } = false;
        public int BigMult { get; set; } = 8;
        public Dictionary<string, BigData> BigData { get; set; } = new()
        {
            { "(BC)12", null },
            { "(BC)15", null },
            { "(BC)163", null },
            { "(BC)Dehydrator", null }
        };
        public KeybindList ToggleBig { get; set; } = new(new Keybind(SButton.LeftShift, SButton.B));
    }
}

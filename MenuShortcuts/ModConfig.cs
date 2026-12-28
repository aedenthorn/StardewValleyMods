using StardewModdingAPI;
using StardewModdingAPI.Utilities;

namespace MenuShortcuts
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;
        public KeybindList InventoryKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D1));
        public KeybindList SkillsKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D2));
        public KeybindList SocialKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D3));
        public KeybindList MapKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D4));
        public KeybindList CraftingKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D5));
        public KeybindList AnimalsKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D6));
        public KeybindList PowersKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D7));
        public KeybindList CollectionsKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D8));
        public KeybindList OptionsKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D9));
        public KeybindList ExitKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.D0));
    }
}

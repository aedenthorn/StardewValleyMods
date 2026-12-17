
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;

namespace PettingAnimation
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public KeybindList HotKey { get; set; } = new(new Keybind(SButton.LeftShift, SButton.H));
        public bool AlwaysAllowPet { get; set; } = true;
        public bool PetFarmAnimals { get; set; } = false;
        public int FrameMilliseconds { get; set; } = 300;
        public int MovementTicks { get; set; } = 15;
        public bool Debug { get; set; } = false;
    }
}

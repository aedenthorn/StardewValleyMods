using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using System.Collections.Generic;

namespace SwitchableMannequins
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public KeybindList SwitchKey { get; set; } = new KeybindList(new Keybind(SButton.LeftShift, SButton.MouseLeft));
        public int LeavesPerCup { get; set; } = 1;
        public int TeaMinutes { get; set; } = 30;
        public bool ManualBrewCoffee { get; set; } = true;
        public int BeansPerCup { get; set; } = 5;
        public int CoffeeMinutes { get; set; } = 30;
        public string TeaSetTrader { get; set; } = "SeedShop";
        public int TeaSetPrice { get; set; } = 50000;
        public string TeaSetCurrency { get; set; } = "";
        public string CoffeeMakerTrader { get; set; } = "DesertTrade";
        public int CoffeeMakerPrice { get; set; } = 100;
        public string CoffeeMakerCurrency { get; set; } = "(O)749";
    }
}

using Microsoft.Xna.Framework;
using StardewModdingAPI;
using System.Collections.Generic;

namespace FunctionalTeaSet
{
    public class ModConfig
    {
        public bool ModEnabled { get; set; } = true;
        public bool ShowSteam { get; set; } = true;
        public int LeavesPerCup { get; set; } = 1;
        public int TeaMinutes { get; set; } = 30;
        public bool ManualBrewCoffee { get; set; } = true;
        public bool AutoCoffee { get; set; } = true;
        public bool AutoTea { get; set; } = true;
        public int BeansPerCup { get; set; } = 5;
        public int CoffeeMinutes { get; set; } = 30;
        public string TeaSetTrader { get; set; } = "SeedShop";
        public int TeaSetPrice { get; set; } = 50000;
        public string TeaSetCurrency { get; set; } = "";
        public string CoffeeMakerTrader { get; set; } = "DesertTrade";
        public int CoffeeMakerPrice { get; set; } = 100;
        public string CoffeeMakerCurrency { get; set; } = "(O)749";
        public SButton TripleShotEspressoModKey { get; set; } = SButton.LeftShift;
        public int EspressoTimeMult { get; set; } = 3;
        public SButton StardropTeaModKey { get; set; } = SButton.LeftShift;
        public string StardropTeaAdditive { get; set; } = "(O)917";
        public int StardropTimeMult { get; set; } = 3;
        public int StardropTeaEdibility { get; set; } = 15;
        public int StardropTeaBuffDuration { get; set; } = 360;
        public int StardropTeaBuffLuck { get; set; } = 1;
        public int StardropTeaBuffSpeed { get; set; } = 1;
        public int StardropTeaBuffMaxStamina { get; set; } = 50;

    }
}

using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Newtonsoft.Json;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Menus;
using StardewValley.Objects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using Object = StardewValley.Object;

namespace Incursions
{
    public partial class ModEntry
    {
        public static (string, Point) NewIncursion(Object instance)
        {
            if(!IncursionDict.Any())
            {
                SMonitor.Log("No incursions found!", LogLevel.Warn);
                return (null, Point.Zero);
            }
            var kvp = Game1.random.Choose(IncursionDict.ToArray());
            if (GetChoice(kvp.Value.Locations) is not LocationChoice choice)
            {
                SMonitor.Log("No valid location for incursion!", LogLevel.Warn);
                return (null, Point.Zero);
            }
            instance.modData[incursionKey] = kvp.Key;
            instance.modData[locationKey] = choice.Name;
            instance.modData[tileKey] = choice.Tile.X + "," + choice.Tile.Y;
            return (choice.Name, choice.Tile);
        }

        public static BaseChoice GetChoice(BaseChoice[] choices)
        {
            if(!choices.Any())
                return null;
            BaseChoice chosen = null;
            if (choices[0].Weight > 0)
            {
                float totalWeight = choices.Sum(c => c.Weight);
                double randomValue = Game1.random.NextDouble() * totalWeight;
                float cumulativeWeight = 0f;
                foreach (var choice in choices)
                {
                    cumulativeWeight += choice.Weight;
                    if (randomValue <= cumulativeWeight)
                    {
                        chosen = choice;
                        break;
                    }
                }
            }
            if(chosen == null)
            {
                chosen = Game1.random.Choose(choices);
            }
            if (AccessTools.Field(chosen.GetType(), "SubChoices").GetValue(chosen) is BaseChoice[] subs)
            {
                chosen = GetChoice(subs);
            }
            return chosen;
        }
        public static BaseChoice[] GetChoices(BaseChoice[] choices, List<BaseChoice> chosen)
        {
            if(!choices.Any())
                return null;
            chosen ??= new List<BaseChoice>();
            var weightedChoices = choices.Where(c => c.Weight > 0);
            if (weightedChoices.Any())
            {
                float totalWeight = choices.Sum(c => c.Weight);
                double randomValue = Game1.random.NextDouble() * totalWeight;
                float cumulativeWeight = 0f;
                foreach (var choice in weightedChoices)
                {
                    cumulativeWeight += choice.Weight;
                    if (randomValue <= cumulativeWeight)
                    {
                        chosen.Add(choice);
                        break;
                    }
                }
            }
            foreach(var choice in choices.Where(c => c.Weight == 0))
            {
                if (Game1.random.NextDouble() <= choice.Chance)
                {
                    chosen.Add(choice);
                }
            }
            for(int i = chosen.Count - 1; i >= 0; i--)
            {
                var choice = chosen[i];
                if (AccessTools.Field(choice.GetType(), "SubChoices").GetValue(choice) is BaseChoice[] subs)
                {
                    chosen.RemoveAt(i);
                    GetChoices(subs, chosen);
                }
            }
            return chosen.ToArray();
        }
    }
}
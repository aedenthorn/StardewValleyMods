using StardewModdingAPI;
using StardewValley;
using System.Collections.Generic;

namespace MapTokens
{
    internal class LayerTileIndexAt
    {
        public static IMonitor SMonitor => ModEntry.SMonitor;
        /*********
        ** Public methods
        *********/
        /****
        ** Metadata
        ****/
        /// <summary>Get whether the token allows input arguments (e.g. an NPC name for a relationship token).</summary>
        public bool AllowsInput()
        {
            return true;
        }

        /****
        ** State
        ****/
        /// <summary>Update the values when the context changes.</summary>
        /// <returns>Returns whether the value changed, which may trigger patch updates.</returns>
        public bool UpdateContext()
        {
            return true;
        }

        /// <summary>Get whether the token is available for use.</summary>
        public bool IsReady()
        {
            return Context.IsWorldReady;
        }

        /// <summary>Get the current values.</summary>
        /// <param name="input">The input arguments, if applicable.</param>
        public IEnumerable<string> GetValues(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                SMonitor.Log($"LayerTileIndex no input");
                yield return "-1";
                yield break;
            }
            SMonitor.Log($"LayerTileIndex getting index for {input}");
            var split = input?.Split(":"); // location:layer:x:y
            if(split?.Length != 4)
            {
                SMonitor.Log("LayerTileIndex invalid data", LogLevel.Warn);
                yield return "-1";
                yield break;
            }
            var loc = Game1.getLocationFromName(split[0]);
            if(loc is null)
            {
                SMonitor.Log("LayerTileIndex invalid location {split[0]}", LogLevel.Warn);
                yield return "-1";
                yield break;
            }

            if (!int.TryParse(split[2], out var x) || !int.TryParse(split[3], out var y))
            {
                SMonitor.Log($"LayerTileIndex invalid coordinates {split[2]},{split[3]}", LogLevel.Warn);
                yield return "-1";
                yield break;
            }
            string index = loc.getTileIndexAt(x, y, split[1]).ToString() ?? "-1";
            SMonitor.Log($"returning {index}");
            yield return index;
        }
    }
}
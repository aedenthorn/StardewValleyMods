using StardewModdingAPI;
using StardewValley;
using StardewValley.Quests;

namespace DMT
{
    internal class LayerTileIndexAt
    {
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

        /// <summary>Whether the token may return multiple values for the given input.</summary>
        /// <param name="input">The input arguments, if applicable.</param>
        public bool CanHaveMultipleValues(string input = null)
        {
            return false;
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
            var split = input?.Split("|"); // layer|x|y
            if (split?.Length != 3 || !int.TryParse(split[1], out var x) || !int.TryParse(split[2], out var y))
                yield break;

            yield return Game1.currentLocation?.getTileIndexAt(x, y, split[0]).ToString() ?? "-1";
        }
    }
}
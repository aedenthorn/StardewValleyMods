using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using StardewValley;
using System;
using Object = StardewValley.Object;

namespace BigCraftables
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Object), nameof(Object.draw), new Type[] { typeof(SpriteBatch), typeof(int), typeof(int), typeof(float) })]
        public class Object_draw_Patch
        {
            public static bool Prefix(Object __instance, SpriteBatch spriteBatch, int x, int y, float alpha)
            {

                if(!Config.ModEnabled)
                    return true;
                if (__instance.modData.TryGetValue(bigKey, out var path))
                {
                    if (path.StartsWith(":"))
                        return false;
                    Vector2 position = Game1.GlobalToLocal(Game1.viewport, new Vector2((float)(x * 64), (float)(y * 64 - 128)));

                    float draw_layer = Math.Max(0f, (float)((y + 1) * 64 - 24) / 10000f) + (float)x * 1E-05f;
                    int offset = 0;
                    if (__instance.showNextIndex.Value)
                    {
                        offset = 1;
                    }
                    var texture = SHelper.GameContent.Load<Texture2D>(path);
                    spriteBatch.Draw(texture, position, new Rectangle(offset * 32, 0, 32, 64), Color.White * alpha, 0, Vector2.Zero, 4f, SpriteEffects.None, draw_layer);
                    return false;
                }
                return true;
            }
        }
        [HarmonyPatch(typeof(Object), nameof(Object.placementAction))]
        public class Object_placementAction_Patch
        {
            public static void Postfix(Object __instance, GameLocation location, int x, int y, Farmer who)
            {

                if(!Config.ModEnabled || !BigCraftableDictionary.TryGetValue(__instance.QualifiedItemId, out var path))
                    return;
                x /= 64;
                y /= 64;
                if(IsMain(location, __instance.QualifiedItemId, x, y))
                {
                    SetMain(location, __instance, path, x, y);
                }
                else if(TryGetMain(location, __instance.QualifiedItemId, x, y, out var X, out var Y))
                {
                    SetMain(location, location.Objects[new(X, Y)], path, X, Y);
                }
            }
        }
    }
}
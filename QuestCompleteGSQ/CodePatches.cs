using HarmonyLib;
using StardewValley.Quests;

namespace QuestCompleteGSQ
{
    public partial class ModEntry
    {
        [HarmonyPatch(typeof(Quest), nameof(Quest.questComplete))]
        public class Quest_questComplete_Patch
        {
            public static void Prefix(Quest __instance)
            {
                if (!Config.ModEnabled || __instance.completed.Value)
                    return;
                IncrementCount(__instance.id.Value);
            }

        }
        [HarmonyPatch(typeof(SecretLostItemQuest), nameof(SecretLostItemQuest.questComplete))]
        public class SecretLostItemQuest_questComplete_Patch
        {
            public static void Prefix(SecretLostItemQuest __instance)
            {
                if (!Config.ModEnabled || __instance.completed.Value)
                    return;
                IncrementCount(__instance.id.Value);
            }
        }
    }
}
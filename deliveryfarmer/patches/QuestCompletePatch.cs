namespace DeliveryFarmer.Patches;

using StardewValley.Quests;

internal static class QuestCompletePatch
{
    // Stardew returns early for an already completed quest, but Harmony still runs the postfix.
    internal static void Prefix(Quest __instance, out bool __state)
    {
        __state = !__instance.completed.Value;
    }

    internal static void Postfix(Quest __instance, bool __state)
    {
        if (__state && __instance.completed.Value && __instance.id.Value is string questId)
        {
            QuestPatches.Service.OnQuestCompleted(questId);
        }
    }
}

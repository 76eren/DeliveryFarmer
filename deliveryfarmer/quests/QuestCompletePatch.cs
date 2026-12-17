namespace DeliveryFarmer.Quests;

using HarmonyLib;
using StardewValley.Quests;

[HarmonyPatch(typeof(Quest), nameof(Quest.questComplete))]
internal static class QuestCompletePatch
{
    private static Action<string>? onCompleted;

    internal static void Apply(string modId, Action<string> callback)
    {
        onCompleted = callback;
        new Harmony(modId).CreateClassProcessor(typeof(QuestCompletePatch)).Patch();
    }

    // Stardew returns early for an already completed quest, but Harmony still runs the postfix.
    private static void Prefix(Quest __instance, out bool __state)
    {
        __state = !__instance.completed.Value;
    }

    private static void Postfix(Quest __instance, bool __state)
    {
        if (__state && __instance.completed.Value && __instance.id.Value is string questId)
        {
            onCompleted?.Invoke(questId);
        }
    }
}

namespace DeliveryFarmer.Patches;

using StardewValley.Quests;

internal static class QuestDescriptionPatch
{
    internal static void Postfix(Quest __instance, ref string __result)
    {
        if (!__instance.completed.Value && __instance.id.Value is string questId)
        {
            __result = QuestPatches.Service.GetQuestDescription(questId, __result);
        }
    }
}

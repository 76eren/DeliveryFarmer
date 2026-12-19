namespace DeliveryFarmer.Patches;

using DeliveryFarmer.Quests;
using HarmonyLib;
using StardewValley;
using StardewValley.Quests;

internal static class QuestPatches
{
    internal static QuestService Service { get; private set; } = null!;

    internal static void Apply(string modId, QuestService service)
    {
        Service = service;
        Harmony harmony = new Harmony(modId);

        harmony.Patch(
            original: AccessTools.Method(typeof(Quest), nameof(Quest.questComplete), Type.EmptyTypes),
            prefix: new HarmonyMethod(typeof(QuestCompletePatch), nameof(QuestCompletePatch.Prefix)),
            postfix: new HarmonyMethod(typeof(QuestCompletePatch), nameof(QuestCompletePatch.Postfix))
        );

        harmony.Patch(
            original: AccessTools.Method(typeof(Quest), nameof(Quest.GetDescription), Type.EmptyTypes),
            postfix: new HarmonyMethod(typeof(QuestDescriptionPatch), nameof(QuestDescriptionPatch.Postfix))
        );

        harmony.Patch(
            original: AccessTools.Method(typeof(Quest), nameof(Quest.OnNpcSocialized), new Type[] { typeof(NPC), typeof(bool) }),
            postfix: new HarmonyMethod(typeof(QuestPaymentPatch), nameof(QuestPaymentPatch.Postfix))
        );
    }
}

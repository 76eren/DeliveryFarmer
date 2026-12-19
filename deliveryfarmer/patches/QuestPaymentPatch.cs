namespace DeliveryFarmer.Patches;

using StardewModdingAPI;
using StardewValley;
using StardewValley.Quests;

internal static class QuestPaymentPatch
{
    // Preferably I would not have used harmony for this
    // The reason I did use harmony rather than use OnMenuChanged() is because OnMenuChanged() gets triggered if it detects a dialogue box.
    // that means that if you gift a NPC or complete another delivery for the NPC or if you have exhausted the dialogues for the day you could get unwanted behavior. 
    internal static void Postfix(Quest __instance, NPC npc, bool probe, ref bool __result)
    {
        // Stardew also checks social quests when offering an item or opening other dialogue.
        if (__result || !Context.IsWorldReady || Game1.eventUp || Game1.dialogueUp
            || Game1.activeClickableMenu is not null || Game1.player.ActiveObject is not null)
        {
            return;
        }

        __result = QuestPatches.Service.TryPayNpc(__instance, npc, probe);
    }
}

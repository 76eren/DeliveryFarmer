namespace DeliveryFarmer.Quests;

using StardewValley;

internal static class Consequences
{
    internal static void RemoveQuestAndFine(QuestDefinition quest, int amount, string? failedQuestMailId = null)
    {
        RemoveQuest(quest.Id);
        RemoveMoney(amount);

        if (failedQuestMailId is not null)
        {
            ScheduleMailForFailedQuest(failedQuestMailId);
        }
    }

    internal static void RemoveQuest(string questId)
    {
        Game1.player.removeQuest(questId);
    }

    internal static void RemoveMoney(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Game1.player.Money = Math.Max(0, Game1.player.Money - amount);
    }

    internal static void ScheduleMailForFailedQuest(string mailId)
    {
        Game1.player.mailReceived.Add($"eren76.DeliveryFarmer.Schedule.{mailId}");
    }

    internal static void LockOutOfSave()
    {
        Game1.ExitToTitle(null);
    }
}

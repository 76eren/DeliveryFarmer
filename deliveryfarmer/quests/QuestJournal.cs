namespace DeliveryFarmer.Quests;

using StardewValley;
using StardewValley.Quests;

internal sealed class QuestJournal
{
    internal Farmer Player { get; }
    private readonly string modId;

    private string StartedKey(QuestDefinition quest) => $"{modId}/QuestStarted/{quest.Id}";
    private string FailedKey(QuestDefinition quest) => $"{modId}/QuestFailed/{quest.Id}";

    internal bool HasStarted(QuestDefinition quest) => Player.modData.ContainsKey(this.StartedKey(quest));
    internal bool HasFailed(QuestDefinition quest) => Player.modData.ContainsKey(this.FailedKey(quest));
    internal void MarkFailed(QuestDefinition quest) => Player.modData[this.FailedKey(quest)] = "true";

    internal QuestJournal(Farmer player, string modId)
    {
        Player = player;
        this.modId = modId;
    }

    internal void SuppressMailAttachment(QuestDefinition quest)
    {
        Player.mailReceived.Add("NOQUEST_" + quest.Id);
    }

    private Quest? Find(QuestDefinition quest) =>
        Player.questLog.FirstOrDefault(entry => entry.id.Value == quest.Id);

    internal bool IsActive(QuestDefinition quest) =>
        Find(quest) is Quest entry && !entry.completed.Value;

    internal void CompleteIfActive(QuestDefinition quest)
    {
        if (IsActive(quest))
        {
            Player.completeQuest(quest.Id);
        }
    }

    internal bool TryAddOrTrack(QuestDefinition quest, int? daysLeft)
    {
        // Stardew can add the quest before MFM marks the letter as read.
        Quest? entry = Find(quest);
        if (entry is null)
        {
            Player.addQuest(quest.Id);
            entry = Find(quest);
            if (entry is null)
            {
                return false;
            }
        }

        Player.modData[this.StartedKey(quest)] = "true";
        if (quest.Start is AfterMailRead)
        {
            SuppressMailAttachment(quest);
        }

        if (daysLeft is int remaining && !entry.completed.Value)
        {
            UpdateDeadlineDescription(quest, entry, remaining);
        }
        return true;
    }

    internal void RefreshCountdown(QuestDefinition quest, int daysLeft)
    {
        if (Find(quest) is Quest entry && !entry.completed.Value)
        {
            UpdateDeadlineDescription(quest, entry, daysLeft);
        }
    }

    private static void UpdateDeadlineDescription(QuestDefinition definition, Quest activeQuest, int daysRemaining)
    {
        string countdown = daysRemaining == 1
            ? "Final day to complete this quest."
            : $"{daysRemaining} days left.";
        string description = $"{definition.Description}\n\n{countdown}";

        // The first read initializes Stardew's lazy description before we replace it.
        if (activeQuest.questDescription != description)
        {
            activeQuest.questDescription = description;
        }
    }

    internal bool IsMailReady(QuestDefinition quest, AfterMailRead mail, int today)
    {
        if (Player.mailReceived.Contains(mail.MailId) || Player.hasQuest(quest.Id))
        {
            return true;
        }

        if (!mail.StartNextDayIfUnread)
        {
            return false;
        }

        // Mail Framework Mod adds this flag when the unread letter enters the mailbox.
        string availableFlag = $"{modId}/MailAvailable/{quest.Id}";
        if (!Player.modData.TryGetValue(availableFlag, out string? availableDay))
        {
            if (!Player.mailReceived.Contains(mail.MailId + "::Valid"))
            {
                return false;
            }

            availableDay = today.ToString();
            Player.modData[availableFlag] = availableDay;
        }

        return int.TryParse(availableDay, out int firstDay) && today > firstDay;
    }
}

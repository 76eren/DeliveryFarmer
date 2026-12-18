namespace DeliveryFarmer.Quests;

using StardewValley;

internal sealed class QuestJournal
{
    internal Farmer Player { get; }
    private readonly string modId;

    private string StartedKey(QuestDefinition quest) => $"{modId}/QuestStarted/{quest.Id}";
    private string FailedKey(QuestDefinition quest) => $"{modId}/QuestFailed/{quest.Id}";
    private string LockoutKey => $"{modId}/LockedOut";

    internal bool HasStarted(QuestDefinition quest) => Player.modData.ContainsKey(this.StartedKey(quest));
    internal bool HasFailed(QuestDefinition quest) => Player.modData.ContainsKey(this.FailedKey(quest));
    internal bool IsLockedOut => Player.modData.ContainsKey(this.LockoutKey);
    internal void MarkLockedOut() => Player.modData[this.LockoutKey] = "true";
    internal void ScheduleMail(SendMail mail) => Player.mailReceived.Add(mail.ScheduleFlag);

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

    internal bool IsActive(QuestDefinition quest) =>
        Player.questLog.Any(entry => entry.id.Value == quest.Id && !entry.completed.Value);

    internal void CompleteIfActive(QuestDefinition quest)
    {
        if (IsActive(quest))
        {
            Player.completeQuest(quest.Id);
        }
    }

    internal bool TryAddOrTrack(QuestDefinition quest)
    {
        // Stardew can add the quest before MFM marks the letter as read.
        if (!Player.hasQuest(quest.Id))
        {
            Player.addQuest(quest.Id);
            if (!Player.hasQuest(quest.Id))
            {
                return false;
            }
        }

        Player.modData[this.StartedKey(quest)] = "true";
        if (quest.Start is AfterMailRead)
        {
            SuppressMailAttachment(quest);
        }

        return true;
    }

    // MFM sets this flag when the letter enters the mailbox and clears it when read.
    internal bool HasUnreadMail(AfterMailRead mail)
    {
        return Player.mailReceived.Contains(mail.MailId + "::Valid") && !Player.mailReceived.Contains(mail.MailId);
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

        string availableFlag = $"{modId}/MailAvailable/{quest.Id}";
        if (!Player.modData.TryGetValue(availableFlag, out string? availableDay))
        {
            if (!HasUnreadMail(mail))
            {
                return false;
            }

            availableDay = today.ToString();
            Player.modData[availableFlag] = availableDay;
        }

        return int.TryParse(availableDay, out int firstDay) && today > firstDay;
    }
}

namespace DeliveryFarmer.Quests;

using StardewModdingAPI;
using StardewValley;
using StardewValley.Quests;

internal sealed class QuestLifecycle
{
    private readonly QuestIndex index;
    private readonly IMonitor monitor;

    internal QuestLifecycle(QuestIndex index, IMonitor monitor)
    {
        this.index = index;
        this.monitor = monitor;
    }

    // Return false when a missed deadline sends the player back to the title screen.
    internal bool TryStartDay(QuestJournal journal, WorldDate today)
    {
        if (journal.IsLockedOut)
        {
            Game1.ExitToTitle(null);
            return false;
        }

        foreach (QuestDefinition quest in index.All)
        {
            if (CanStart(journal, quest, today.TotalDays) && IsReady(journal, quest, today))
            {
                StartQuest(journal, quest);
            }
        }

        return true;
    }

    private bool CanStart(QuestJournal journal, QuestDefinition quest, int today) =>
        !journal.HasStarted(quest) && !journal.HasFailed(quest) && index.DaysRemaining(quest, today) is null or > 0;

    private static bool IsReady(QuestJournal journal, QuestDefinition quest, WorldDate today) => quest.Start switch
    {
        OnDate date => today.Year == date.Year && today.SeasonKey == date.Season && today.DayOfMonth == date.Day,
        AfterMailRead mail => journal.IsMailReady(quest, mail, today.TotalDays),
        _ => false
    };

    internal void ReceiveMail(QuestJournal journal, string mailId, int today)
    {
        foreach (QuestDefinition quest in index.ByMail[mailId])
        {
            if (CanStart(journal, quest, today))
            {
                StartQuest(journal, quest);
            }
        }
    }

    private void StartQuest(QuestJournal journal, QuestDefinition quest)
    {
        if (journal.TryAddOrTrack(quest))
        {
            monitor.Log($"Started quest {quest.Id}.", LogLevel.Debug);
        }
        else
        {
            monitor.LogOnce($"Could not start quest {quest.Id}. Check its Data/Quests entry.", LogLevel.Warn);
        }
    }

    internal string GetDescription(QuestJournal journal, string questId, string description, int today)
    {
        if (!this.index.ById.TryGetValue(questId, out QuestDefinition? quest)
            || quest.Deadline is null || !journal.HasStarted(quest) || journal.HasFailed(quest)
            || index.DaysRemaining(quest, today) is not int daysLeft || daysLeft < 1)
        {
            return description;
        }

        string countdown = daysLeft == 1
            ? "Final day to complete this quest."
            : $"{daysLeft} days left.";
        if (quest.Deadline.Consequences.Any(consequence => consequence is LockOutOfSave))
        {
            countdown += "\nFailing this quest will get you evicted from the farm.";
        }

        return $"{description}\n\n{countdown}";
    }

    internal void TalkTo(QuestJournal journal, string speakerName)
    {
        foreach (QuestDefinition quest in index.BySpeaker[speakerName])
        {
            journal.CompleteIfActive(quest);
        }
    }

    // This is a bit of a hack and a concequence of using Harmony
    internal bool TryPayNpc(QuestJournal journal, Quest entry, NPC npc, bool probe)
    {
        if (entry.completed.Value || entry.id.Value is not string questId
            || !index.ById.TryGetValue(questId, out QuestDefinition? quest)
            || quest.Goal is not PayNpc payment || payment.NpcName != npc.Name)
        {
            return false;
        }

        if (!journal.HasStarted(quest) || journal.HasFailed(quest) || !journal.Player.questLog.Contains(entry)
            || index.DaysRemaining(quest, Game1.Date.TotalDays) < 1
            || payment.Amount <= 0 || journal.Player.Money < payment.Amount)
        {
            return false;
        }

        if (probe)
        {
            return true;
        }

        Dialogue reaction = new Dialogue(npc, null, payment.Reaction);

        // Only charge once Stardew has accepted the completion.
        entry.questComplete();
        if (!entry.completed.Value)
        {
            return false;
        }

        journal.Player.Money -= payment.Amount;
        npc.CurrentDialogue.Push(reaction);
        Game1.drawDialogue(npc);
        return true;
    }

    internal void CompleteQuest(QuestJournal journal, string questId)
    {
        if (!index.ById.TryGetValue(questId, out QuestDefinition? quest)
            || quest.Goal.Rewards.Length == 0 || !journal.HasStarted(quest) || journal.HasFailed(quest))
        {
            return;
        }

        foreach (QuestReward reward in quest.Goal.Rewards)
        {
            try
            {
                Rewards.Execute(journal, reward);
            }
            catch (Exception ex)
            {
                monitor.Log($"Could not grant {reward} for {quest.Id}. {ex}", LogLevel.Error);
            }
        }
    }

    internal void EndDay(QuestJournal journal, int today)
    {
        foreach (QuestDefinition quest in index.ByDeadline[today])
        {
            if (journal.HasStarted(quest))
            {
                if (journal.IsActive(quest))
                {
                    ApplyMissedDeadline(journal, quest);
                }
            }

            // I am still not sure if this is the correct approach to prevent the player from exploiting the mail system...
            else if (quest.Start is AfterMailRead mail)
            {
                // Block late acceptance even if the letter hasn't arrived yet.
                journal.SuppressMailAttachment(quest);

                // This makes sure the player cannot exploit skipping a punishment by just not reading the mail the quest triggers
                if (journal.HasUnreadMail(mail))
                {
                    ApplyMissedDeadline(journal, quest);
                }
            }
        }
    }

    private static void ApplyMissedDeadline(QuestJournal journal, QuestDefinition quest)
    {
        if (quest.Deadline is null || journal.HasFailed(quest))
        {
            return;
        }

        foreach (QuestConsequence consequence in quest.Deadline.Consequences)
        {
            Consequences.Execute(journal, quest, consequence);
        }

        journal.MarkFailed(quest);
    }
}

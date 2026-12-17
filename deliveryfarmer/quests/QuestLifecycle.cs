namespace DeliveryFarmer.Quests;

using StardewModdingAPI;
using StardewValley;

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
    internal bool TryStartDay(QuestJournal journal, WorldDate today, bool firstDayAfterLoad)
    {
        foreach (QuestDefinition quest in index.All)
        {
            int? daysLeft = index.DaysRemaining(quest, today.TotalDays);
            // Reconcile older deadlines on load. During play only yesterday's can have just expired.
            if (!firstDayAfterLoad && daysLeft < 0)
            {
                continue;
            }

            bool started = journal.HasStarted(quest);
            if (quest.Start is AfterMailRead && (daysLeft < 1 || (firstDayAfterLoad && started)))
            {
                journal.SuppressMailAttachment(quest);
            }

            if (daysLeft < 1)
            {
                bool failed = started && ApplyMissedDeadline(journal, quest);
                if (failed && quest.Deadline?.LockOutAfterMissed == true)
                {
                    Consequences.LockOutOfSave();
                    return false;
                }
                continue;
            }

            if (started)
            {
                if (daysLeft is int remaining)
                {
                    journal.RefreshCountdown(quest, remaining);
                }
                continue;
            }

            if (IsReady(journal, quest, today))
            {
                StartQuest(journal, quest, daysLeft);
            }
        }

        return true;
    }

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
            if (!journal.HasStarted(quest))
            {
                StartQuest(journal, quest, index.DaysRemaining(quest, today));
            }
        }
    }

    private void StartQuest(QuestJournal journal, QuestDefinition quest, int? daysLeft)
    {
        if (daysLeft < 1 || journal.HasFailed(quest))
        {
            return;
        }

        if (journal.TryAddOrTrack(quest, daysLeft))
        {
            monitor.Log($"Started quest {quest.Id}.", LogLevel.Debug);
        }
        else
        {
            monitor.LogOnce($"Could not start quest {quest.Id}. Check its Data/Quests entry.", LogLevel.Warn);
        }
    }

    internal void TalkTo(QuestJournal journal, string speakerName)
    {
        foreach (QuestDefinition quest in index.BySpeaker[speakerName])
        {
            journal.CompleteIfActive(quest);
        }
    }

    internal void EndDay(QuestJournal journal, int today)
    {
        foreach (QuestDefinition quest in index.ByDeadline[today])
        {
            if (journal.HasStarted(quest))
            {
                ApplyMissedDeadline(journal, quest);
            }
        }
    }

    private static bool ApplyMissedDeadline(QuestJournal journal, QuestDefinition quest)
    {
        // A prior failure can still require lockout after the quest has left the journal.
        if (journal.HasFailed(quest))
        {
            return true;
        }

        if (quest.Deadline is null || !journal.IsActive(quest))
        {
            return false;
        }

        quest.Deadline.OnMissed(quest);
        journal.MarkFailed(quest);
        return true;
    }
}

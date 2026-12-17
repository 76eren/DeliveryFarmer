namespace DeliveryFarmer.Quests;

internal static class Consequences
{
    internal static void Execute(QuestJournal journal, QuestDefinition quest, QuestConsequence consequence)
    {
        switch (consequence)
        {
            case Fine fine:
                if (fine.Amount < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(fine.Amount));
                }
                journal.Player.Money = Math.Max(0, journal.Player.Money - fine.Amount);
                break;

            case RemoveQuest:
                journal.Player.removeQuest(quest.Id);
                break;

            case SendMail mail:
                journal.ScheduleMail(mail.MailId);
                break;

            case LockOutOfSave:
                // Let the day finish saving before returning to the title screen.
                journal.MarkLockedOut();
                break;

            default:
                throw new NotSupportedException($"Unsupported consequence for {quest.Id}: {consequence}");
        }
    }
}

namespace DeliveryFarmer.Quests;

using StardewValley;

// Built once from the catalogue. Player progress belongs to QuestJournal.
internal sealed class QuestIndex
{
    internal IReadOnlyList<QuestDefinition> All { get; }
    internal IReadOnlyDictionary<string, QuestDefinition> ById { get; }
    internal ILookup<string, QuestDefinition> ByMail { get; }
    internal ILookup<string, QuestDefinition> BySpeaker { get; }
    internal ILookup<int, QuestDefinition> ByDeadline { get; }
    internal IReadOnlyList<SendMail> FailureMails { get; }
    private readonly Dictionary<string, int> deadlineDays;

    internal QuestIndex(IReadOnlyList<QuestDefinition> quests)
    {
        this.All = quests;
        this.ById = quests.ToDictionary(quest => quest.Id);
        this.ByMail = quests.Where(quest => quest.Start is AfterMailRead)
            .ToLookup(quest => ((AfterMailRead)quest.Start).MailId);
        this.BySpeaker = quests.Where(quest => quest.Goal is TalkToNpc)
            .ToLookup(quest => ((TalkToNpc)quest.Goal).NpcName);

        QuestDefinition[] timed = quests.Where(quest => quest.Deadline is not null).ToArray();
        this.FailureMails = timed.SelectMany(quest => quest.Deadline!.Consequences)
            .OfType<SendMail>()
            .Distinct()
            .ToArray();
        this.deadlineDays = timed.ToDictionary(quest => quest.Id, quest => DayNumber(quest.Deadline!.LastDay));
        this.ByDeadline = timed.ToLookup(quest => deadlineDays[quest.Id]);
    }

    internal int? DaysRemaining(QuestDefinition quest, int today)
    {
        return this.deadlineDays.TryGetValue(quest.Id, out int dueDay) ? dueDay - today + 1 : null;
    }

    private static int DayNumber(OnDate date) =>
        new WorldDate(date.Year, date.Season, date.Day).TotalDays;
}

namespace DeliveryFarmer;

internal static class QuestCatalog
{
    internal static readonly QuestDefinition[] All =
    {
        new(
            Id: "eren76.DeliveryFarmer.BringHaleyDaffodil",
            Title: "A daffodil for Haley",
            Description: "Haley needs a daffodil delivered within two days.",
            Objective: "Bring one daffodil to Haley.",
            Goal: new DeliverItem(NpcName: "Haley", ItemId: "18", Count: 1, Reaction: "Thanks for the delivery!"),
            Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.FirstDelivery"),
            Deadline: new QuestDeadline(
                LastDay: new OnDate(2, "spring", 4),
                OnMissed: quest => Consequences.RemoveQuestAndFine(quest, 100)
            )
        )
    };
}

internal sealed record QuestDefinition(
    string Id,
    string Title,
    string Description,
    string Objective,
    QuestGoal Goal,
    QuestStart Start,
    QuestDeadline? Deadline = null
);

internal sealed record QuestDeadline(
    OnDate LastDay,
    Action<QuestDefinition> OnMissed,
    bool LockOutAfterMissed = false
);

// A quest can be completed in multiple different ways, thus the different QuestGoals
internal abstract record QuestGoal;
internal sealed record TalkToNpc(string NpcName) : QuestGoal;
internal sealed record DeliverItem(string NpcName, string ItemId, int Count, string Reaction) : QuestGoal;

// A quest can be started in multiple different ways, thus the different QuestStarts
internal abstract record QuestStart;
internal sealed record OnDate(int Year, string Season, int Day) : QuestStart;
internal sealed record AfterMailRead(
    string MailId,
    bool StartNextDayIfUnread = true
) : QuestStart;

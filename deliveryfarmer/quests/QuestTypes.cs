namespace DeliveryFarmer.Quests;

// Needs to be provided when creating a new quest
internal sealed record QuestDefinition(
    string Id,
    string Title,
    string Description,
    string Objective,
    QuestGoal Goal,
    QuestStart Start,
    QuestDeadline? Deadline = null
);

// A quest may have a deadline, but doesn't need to
internal sealed record QuestDeadline(
    OnDate LastDay,
    Action<QuestDefinition> OnMissed, // There can be multiple concequences for missing a quest
    bool LockOutAfterMissed = false
);

// A quest can be completed in multiple ways, thus the different QuestGoals
internal abstract record QuestGoal;
internal sealed record TalkToNpc(string NpcName) : QuestGoal;
internal sealed record DeliverItem(string NpcName, string ItemId, int Count, string Reaction) : QuestGoal;


// A quest can be started in multiple ways, thus the different QuestStarts
internal abstract record QuestStart;
internal sealed record OnDate(int Year, string Season, int Day) : QuestStart;
internal sealed record AfterMailRead(
    string MailId,
    bool StartNextDayIfUnread = true
) : QuestStart;

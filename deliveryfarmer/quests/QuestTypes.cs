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

// A deadline can have zero or more consequences, executed in declaration order.
internal sealed record QuestDeadline(
    OnDate LastDay,
    params QuestConsequence[] Consequences
);

internal abstract record QuestConsequence;
internal sealed record Fine(int Amount) : QuestConsequence;
internal sealed record RemoveQuest() : QuestConsequence;
internal sealed record SendMail(string MailId) : QuestConsequence;
internal sealed record LockOutOfSave() : QuestConsequence;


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

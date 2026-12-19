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
internal sealed record SendMail(string MailId) : QuestConsequence
{
    internal string ScheduleFlag => $"{MailId}.Scheduled";
}
internal sealed record LockOutOfSave() : QuestConsequence;


internal abstract record QuestReward;
internal sealed record GetMoney(int Amount) : QuestReward;
internal sealed record GetItem(string ItemId, int Amount) : QuestReward;


// A quest can be completed in multiple ways, thus the different QuestGoals
internal abstract record QuestGoal(QuestReward[] Rewards);
internal sealed record TalkToNpc(string NpcName, params QuestReward[] Rewards) : QuestGoal(Rewards);
internal sealed record PayNpc( // Note that this is not part of Rewards.Execute as it is handled by QuestPatches.Service.TryPayNpc 
    string NpcName,
    int Amount,
    string Reaction,
    params QuestReward[] Rewards
) : QuestGoal(Rewards);

internal sealed record DeliverItem(
    string NpcName,
    string ItemId,
    int Count,
    string Reaction,
    params QuestReward[] Rewards
) : QuestGoal(Rewards);


// A quest can be started in multiple ways, thus the different QuestStarts
internal abstract record QuestStart;
internal sealed record OnDate(int Year, string Season, int Day) : QuestStart;
internal sealed record AfterMailRead(
    string MailId,
    bool StartNextDayIfUnread = true
) : QuestStart;

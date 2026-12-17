namespace DeliveryFarmer;

using DeliveryFarmer.Quests;

internal static class QuestCatalog
{
    internal static readonly QuestDefinition[] All =
    {
        new(
            Id: "eren76.DeliveryFarmer.IntroduceYourselfToHaley",
            Title: "Meet Haley",
            Description: "Haley wants to meet you, better go see her before she gets mad.",
            Objective: "Meet Haley",
            Goal: new TalkToNpc(NpcName: "Haley"),
            Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.HaleyIntroduction"),
            Deadline: new QuestDeadline(
                LastDay: new OnDate(Year: 1, Season: "spring", Day: 1),
                Consequences: new QuestConsequence[]
                {
                    new LockOutOfSave()
                }
            )
        ),

        new(
            Id: "eren76.DeliveryFarmer.BringHaleyDaffodil",
            Title: "A daffodil for Haley",
            Description: "Haley needs a daffodil.",
            Objective: "Bring one daffodil to Haley.",
            Goal: new DeliverItem(NpcName: "Haley", ItemId: "18", Count: 1, Reaction: "Thanks for the delivery!",
            Rewards: new QuestReward[]{new GetMoney(Amount: 100), new GetItem(ItemId: "388", Amount: 5)}),
            Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.FirstDelivery"),
            Deadline: new QuestDeadline(
                LastDay: new OnDate(Year: 1, Season: "spring", Day: 3),
                Consequences: new QuestConsequence[]
                {
                    new RemoveQuest(),
                    new Fine(100)
                }
            )
        )
    };
}

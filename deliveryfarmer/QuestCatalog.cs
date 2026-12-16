namespace DeliveryFarmer;

using DeliveryFarmer.Quests;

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

namespace DeliveryFarmer;

using DeliveryFarmer.Quests;

internal static class QuestCatalog
{
    internal static readonly QuestDefinition[] All = GetAllQuests();

    private static QuestDefinition[] GetAllQuests()
    {
        List<QuestDefinition> all = new List<QuestDefinition>();
        all.AddRange(GetAllSpringQuests());
        all.AddRange(GetAllSummerQuests());
        all.AddRange(GetAllFallQuests());
        all.AddRange(GetAllWinterQuests());
        return all.ToArray();
    }

    private static QuestDefinition[] GetAllSpringQuests()
    {
        return new QuestDefinition[]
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
                Title: "Handle with care",
                Description: "Haley wants a daffodil for her delivery book.",
                Objective: "Bring Haley 1 Daffodil",
                Goal: new DeliverItem(NpcName: "Haley", ItemId: ItemId.Daffodil.ToId(), Count: 1, Reaction: "Thanks for the delivery!",
                Rewards: new QuestReward[]{new GetMoney(Amount: 100)}),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.FirstDelivery"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 3),
                    Consequences: new QuestConsequence[]
                    {
                        new RemoveQuest(),
                        new Fine(100),
                        new SendMail(MailId: "eren76.DeliveryFarmer.FirstDeliveryFailed")
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.PamIsHungry",
                Title: "Handle with care",
                Description: "Pam is hungry and needs some parsnips.",
                Objective: "Bring Pam 6 Parsnips",
                Goal: new DeliverItem(NpcName: "Pam", ItemId: ItemId.Parsnip.ToId(), Count: 6, Reaction: "About time, kid!$0#$b#I was starting to think you'd forgotten about me.$s#$b#These look pretty good actually...$h#$b#What do you mean I only paid you 10% of the selling price?#$b#If I were you I'd be happy that you even got anything from me. Get out of my face",
                Rewards: new QuestReward[]{new GetMoney(Amount: 21)}), // 10% of 210 (parsnip selling price)
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.PamIsHungry"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 5),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            )


        };
    }

    private static QuestDefinition[] GetAllSummerQuests()
    {
        return Array.Empty<QuestDefinition>();
    }

    private static QuestDefinition[] GetAllFallQuests()
    {
        return Array.Empty<QuestDefinition>();
    }

    private static QuestDefinition[] GetAllWinterQuests()
    {
        return Array.Empty<QuestDefinition>();
    }
}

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
                Title: "Food for Pam",
                Description: "Pam is hungry and needs some parsnips.",
                Objective: "Bring Pam 6 Parsnips",
                Goal: new DeliverItem(NpcName: "Pam", ItemId: ItemId.Parsnip.ToId(), Count: 6, Reaction: "About time, kid!$0#$b#I was starting to think you'd forgotten about me.$s#$b#These look pretty good actually...$h#$b#What do you mean I only paid you 10% of the selling price?#$b#be happy you even got anything from me kid. Get out of my face",
                Rewards: new QuestReward[]{new GetMoney(Amount: 21)}), // 10% of 210 (parsnip selling price)
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.PamIsHungry"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 5),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),
            new(
                Id: "eren76.DeliveryFarmer.GusFish",
                Title: "Fish for a dish",
                Description: "Gus needs some fishes for a dish.",
                Objective: "Bring Gus 5 Bullheads",
                Goal: new DeliverItem(NpcName: "Gus", ItemId: ItemId.Bullhead.ToId(), Count: 5, Reaction: "This is exactly what I needed!$h#$b#Here is your payment... I'll tell Haley about your good work.",
                Rewards: new QuestReward[]{new GetMoney(Amount: 1050)}), // Gus is a fair person and pays full price
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.GusFish"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 3),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.RobinSign",
                Title: "A new sign for the shop",
                Description: "Robin needs a new sign for the shop.",
                Objective: "Bring Robin a new sign",
                Goal: new DeliverItem(NpcName: "Robin", ItemId: ItemId.Wood.ToId(), Count:35, Reaction: "Oh thank you so much! I really needed this urgently!$h#$b#Tell you what, I'll throw you in some extra coin for the trouble",
                Rewards: new QuestReward[]{new GetMoney(Amount: 200)}),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.RobinSign"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 3),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.HaleyWantsMoney",
                Title: "No empty pockets",
                Description: "Haley wants some new shoes.",
                Objective: "Talk to Haley and pay her 550g.",
                Goal: new PayNpc(
                    NpcName: "Haley",
                    Amount: 550,
                    Reaction: "All 550? Perfect!$h#$b#I was going to get the pink ones, but now I think I want the white ones.#$b#Good mutt., @!$h"
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.HaleyWantsMoney"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 5),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.ClintWantsOres",
                Title: "Blacksmith's ores",
                Description: "Clint needs some copper ores.",
                Objective: "Bring clint 15x copper ores.",
                Goal: new DeliverItem(
                    NpcName: "Clint",
                    Reaction: "Thanks for the ores!",
                    ItemId: ItemId.CopperOre.ToId(),
                    Count: 15,
                    Rewards: new QuestReward[]{new GetMoney(Amount: 100)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.ClintWantsOres"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 5),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.AbigailWantsQuartz",
                Title: "Soul food",
                Description: "Abigail wants quartz.",
                Objective: "Bring Abigail 6 quartz.",
                Goal: new DeliverItem(
                    NpcName: "Abigail",
                    Reaction: "Yum! Thanks for the quartz!",
                    ItemId: ItemId.Quartz.ToId(),
                    Count: 6,
                    Rewards: new QuestReward[]{new GetMoney(Amount: 2000)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.AbigailWantsQuartz"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 6),
                    Consequences: new QuestConsequence[]
                    {
                        new SendMail(MailId: "eren76.DeliveryFarmer.AbigailWantsQuartzFailed"),
                        new RemoveQuest(),
                    }
                )
            ),

            // So the idea is that the Abigail quest above doesn't actually lock you out of the game HOWEVER you do kind of need the money she gives you to pay the mayor. 
            new(
                Id: "eren76.DeliveryFarmer.MayorWantsMoney",
                Title: "Tax collection",
                Description: "The mayor wants you to pay your taxes.",
                Objective: "Bring the mayor 2100g.",
                Goal: new PayNpc(
                    NpcName: "Lewis",
                    Reaction: "You're a good citizen, @!$h#$b#Palican Town is lucky to have such a hardworking farmer like you!$h",
                    Amount: 2100
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.MayorWantsMoney"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 6),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),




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

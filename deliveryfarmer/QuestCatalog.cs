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
                Goal: new TalkToNpc(NpcName: NpcName.Haley.ToId()),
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
                Description: "Haley wants something yellow for her picture book and has requested a daffodil, although it sounds less like a request and more like a demand.",
                Objective: "Bring Haley 1 Daffodil",
                Goal: new DeliverItem(NpcName: NpcName.Haley.ToId(), ItemId: ItemId.Daffodil.ToId(), Count: 1, Reaction: "Thanks for the delivery!",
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
                Title: "Drunk and hungry",
                Description: "Pam is hungry and needs some parsnips.",
                Objective: "Bring Pam 6 Parsnips",
                Goal: new DeliverItem(NpcName: NpcName.Pam.ToId(), ItemId: ItemId.Parsnip.ToId(), Count: 6, Reaction: "About time, kid!$0#$b#I was starting to think you'd forgotten about me.$s#$b#These look pretty good actually...$h#$b#What do you mean I only paid you 10% of the selling price?#$b#be happy you even got anything from me kid. Get out of my face",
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
                Goal: new DeliverItem(NpcName: NpcName.Gus.ToId(), ItemId: ItemId.Bullhead.ToId(), Count: 5, Reaction: "This is exactly what I needed!$h#$b#Here is your payment... I'll tell Haley about your good work.",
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
                Title: "The best sign in town",
                Description: "Robin needs wood for a new sign..",
                Objective: "Bring Robin 35 wood",
                Goal: new DeliverItem(NpcName: NpcName.Robin.ToId(), ItemId: ItemId.Wood.ToId(), Count:35, Reaction: "Oh thank you so much! I really needed this urgently!$h#$b#Tell you what, I'll throw you in some extra coin for the trouble",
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
                    Rewards: new QuestReward[]{new GetItem(ItemId.Wood.ToId(), Amount: 200)},
                    NpcName: NpcName.Haley.ToId(),
                    Amount: 550,
                    Reaction: "All 550? Perfect!$h#$b#I was going to get the pink ones, but now I think I want the white ones.#$b#Good mutt., @!$h#$b#I don't really have anything to reward you with, so here is some wood I found yesterday. Maybe you'll need it sometime"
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
                Objective: "Bring Clint 15x copper ores.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Clint.ToId(),
                    Reaction: "Thanks for the ores!",
                    ItemId: ItemId.CopperOre.ToId(),
                    Count: 15,
                    Rewards: new QuestReward[]{new GetMoney(Amount: 100)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.ClintWantsOres"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 6),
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
                    NpcName: NpcName.Abigail.ToId(),
                    Reaction: "Yum! Thanks for the quartz!",
                    ItemId: ItemId.Quartz.ToId(),
                    Count: 6,
                    Rewards: new QuestReward[]{new GetMoney(Amount: 2000)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.AbigailWantsQuartz"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 7),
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
                Title: "Oh no, taxes!",
                Description: "The mayor wants you to pay your taxes.",
                Objective: "Bring the mayor 2100g.",
                Goal: new PayNpc(
                    NpcName: NpcName.Lewis.ToId(),
                    Reaction: "You're a good citizen, @!$h#$b#Pelican Town is lucky to have such a hardworking farmer like you!$h",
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

            new(
                Id: "eren76.DeliveryFarmer.PennyWantsGreenBean",
                Title: "A lesson that grows",
                Description: "Penny wants you to bring her some green beans.",
                Objective: "Bring Penny 5 green beans.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Penny.ToId(),
                    Reaction: "Thanks so much! Now I can finally show Vincent!$h",
                    Count: 5,
                    ItemId: ItemId.GreenBean.ToId()
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.PennyWantsGreenBean"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 17),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            // So with all tasks going on I dont want the player to ignore the mines, so this will give them an extra incentive to go down there and not be surprised if I ask later for something in the mines.
            // Quest starts on the 6th, so 2 weeks currently. Might need tweaking later...
            new(
                Id: "eren76.DeliveryFarmer.BatResearch",
                Title: "Aren't bats for baseball?",
                Description: "Demetrius mentioned he wants to do research on the bats.",
                Objective: "Bring Demetrius 12 bat wings.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Demetrius.ToId(),
                    Reaction: "Thanks so much! The town sure will benefit from this research!$h#$b#I have given you 2000g, I would suggest upgrading your pickaxe and continuing your exploration of the mines.#$b#No really I am being serious this is an actual suggestion...",
                    Count: 12,
                    ItemId: ItemId.BatWing.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(Amount: 2000)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.BatResearch"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 20),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.SummoningTheArchMother",
                Title: "The summoning",
                Description: "Emily wants to summon Mother Arch. Bring her the materials needed for the ritual.",
                Objective: "Bring Emily 3 Topaz.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Emily.ToId(),
                    Reaction: "Thanks so so much farmer! Now I can finally summon the patron!$h#$b#Also please do not mention this to anyone...$s",
                    Count: 3,
                    ItemId: ItemId.Topaz.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(Amount: 500)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.SummoningTheArchMother"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 12),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            // The next day I will send a quest for eggs, so this (optional) quest gives the player money to buy a coop and start raising chickens.
            new(
                Id: "eren76.DeliveryFarmer.CoralGathering",
                Title: "Creative Block",
                Description: "Leah hopes some coral will inspire her next art piece.",
                Objective: "Bring Leah 5 Coral. She will reward you with 3000g",
                Goal: new DeliverItem(
                    NpcName: NpcName.Leah.ToId(),
                    Reaction: "Thanks so so much farmer! Now I can finally attempt to work on my next piece!$h#$b#What was that? It's called a 'creative block'? Oh good to know...$s",
                    Count: 5,
                    ItemId: ItemId.Coral.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(Amount: 3000)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.CoralGathering"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 9),
                    Consequences: new QuestConsequence[]
                    {
                        new RemoveQuest(),
                    }
                )
            ),


            // Needing a brown egg is sadly a limitation and I don't want to patch this with harmony
            // Assuming is quest arrives at 8th and the player immediately starts: building coop takes 3 days and the chicken takes 3 days to grow. We have from the 14th until the 21th which should be enough time 
            new(
                Id: "eren76.DeliveryFarmer.AlexNeedsProteine",
                Title: "In need for some eggs",
                Description: "Alex needs some eggs for his training.",
                Objective: "Bring Alex one brown egg.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Alex.ToId(),
                    Reaction: "Thanks, now I can finally work towards hitting my protein as well!",
                    Count: 1,
                    ItemId: ItemId.BrownEgg.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(Amount: 50)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.AlexNeedsProteine"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 21),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.HerringForWilly",
                Title: "Herring seems nice",
                Description: "Willy needs some herrings for his fishing.",
                Objective: "Bring Willy 3 herrings.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Willy.ToId(),
                    Reaction: "Am I smelling that correctly? You brought me herrings!$h#$b#Thanks for the delivery.",
                    Count: 3,
                    ItemId: ItemId.Herring.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(Amount: 150)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.HerringForWilly"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 12),
                    Consequences: new QuestConsequence[]
                    {
                        new RemoveQuest(),
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.MaruWantsCauliflower",
                Title: "Healthy body healthy mind",
                Description: "Maru needs some cauliflower for her cooking.",
                Objective: "Bring Maru 6 cauliflowers.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Maru.ToId(),
                    Reaction: "So to calculate the limit of the function f(x) = (x² - 4) divided by (x - 2) as x approaches 2...#$b#I might have to use L'Hôpital's rule here, but I think I can also factor the numerator and....#$b#Oh, how long have you been standing there? Cauliflowers? Thanks a bunch, I was really craving those!$h",
                    Count: 6,
                    ItemId: ItemId.Cauliflower.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(Amount: 1000)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.MaruWantsCauliflower"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 26),
                    Consequences: new QuestConsequence[]
                    {
                        new RemoveQuest(),
                        new SendMail(MailId: "eren76.DeliveryFarmer.MaruFailCauliflower"),
                        new Fine(Amount: 100000) // I have no logic for taking away all of the player's money but since there is no way for the player to have that much money it's fine. 
                    }
                )
            ),

            new(
                Id: "eren76.DeliveryFarmer.PresentForHaleyFromAlex",
                Title: "Present for a queen",
                Description: "Alex wants to give Haley a present for her birthday.",
                Objective: "Bring Alex 1 Amethyst.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Alex.ToId(),
                    Reaction: "Awesome! Thanks for the amethyst, I'm sure Haley will like this!$h",
                    Count: 1,
                    ItemId: ItemId.Amethyst.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(Amount: 80)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.PresentForHaleyFromAlex"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 14),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            // Robin asks for 999 but takes only 600 so the farmer can keep wood for the barn.
            new(
                Id: "eren76.DeliveryFarmer.WoodForRobin",
                Title: "Into the woods",
                Description: "Robin needs some extra wood for her client's house.",
                Objective: "Bring Robin 999 pieces of wood.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Robin.ToId(),
                    Reaction: "Thanks, @!$h#$b#I know I asked for 999 pieces of wood, but I found some more in the meantime. I only need 600 now.#$b#Keep the rest. I have a feeling you might need it soon!",
                    Count: 600,
                    ItemId: ItemId.Wood.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(2000)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.WoodForRobin"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 18),
                    Consequences: new QuestConsequence[]
                    {
                        new LockOutOfSave(),
                    }
                )
            ),

            // Another workaround
            new(
                Id: "eren76.DeliveryFarmer.BarnForMarnie",
                Title: "More animal friends!",
                Description: "Marnie wants to help you build a barn. She also needs 15 stone to repair a fence.",
                Objective: "Bring Marnie 15 stone and speak to her about the barn.",
                Goal: new DeliverItem(
                    NpcName: NpcName.Marnie.ToId(),
                    Reaction: "Thanks for the stone, @! Now I can finally fix that old fence.$h#$b#There's something else I wanted to talk to you about. My cows can't produce enough milk for the whole town.#$b#Lewis and I were hoping you could build a barn and help out.#$b#Here's 2,000g to get you started. The sooner you can get that barn built, the better!",
                    Count: 15,
                    ItemId: ItemId.Stone.ToId(),
                    Rewards: new QuestReward[]{new GetMoney(2000)}
                ),
                Start: new AfterMailRead(MailId: "eren76.DeliveryFarmer.BarnForMarnie"),
                Deadline: new QuestDeadline(
                    LastDay: new OnDate(Year: 1, Season: "spring", Day: 19),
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

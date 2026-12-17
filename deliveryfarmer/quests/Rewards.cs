namespace DeliveryFarmer.Quests;

using StardewValley;

internal static class Rewards
{
    internal static void Execute(QuestJournal journal, QuestReward reward)
    {
        switch (reward)
        {
            case GetMoney money:
                if (money.Amount <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(money.Amount));
                }
                journal.Player.Money = (int)Math.Min(int.MaxValue, (long)journal.Player.Money + money.Amount);
                break;

            case GetItem item:
                GiveItems(journal.Player, item);
                break;

            default:
                throw new NotSupportedException($"Unsupported reward: {reward}");
        }
    }

    private static void GiveItems(Farmer player, GetItem reward)
    {
        if (reward.Amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reward.Amount));
        }

        List<Item> items = new List<Item>();
        int remaining = reward.Amount;
        while (remaining > 0)
        {
            Item? item = ItemRegistry.Create(reward.ItemId, remaining, allowNull: true);
            if (item is null || item.Stack < 1)
            {
                throw new ArgumentException($"Could not create reward item '{reward.ItemId}'.");
            }

            items.Add(item);
            remaining -= item.Stack;
        }

        // Show overflow after the NPC dialogue closes.
        player.addItemsByMenuIfNecessary(items, forceQueue: true);
    }
}

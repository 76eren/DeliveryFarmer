namespace DeliveryFarmer;

using DeliveryFarmer.Quests;
using StardewModdingAPI;

public sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        new QuestService(helper, ModManifest, Monitor).Register();
    }
}

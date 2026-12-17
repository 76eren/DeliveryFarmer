namespace DeliveryFarmer;

using DeliveryFarmer.Quests;
using StardewModdingAPI;

public sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        QuestIndex index = new QuestIndex(QuestCatalog.All);
        QuestAssetEditor assets = new QuestAssetEditor(index, helper.Reflection, Monitor);
        QuestLifecycle lifecycle = new QuestLifecycle(index, Monitor);
        QuestService service = new QuestService(ModManifest.UniqueID, lifecycle, assets, Monitor);
        service.Register(helper.Events);
    }
}

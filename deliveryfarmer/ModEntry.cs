using StardewModdingAPI;

namespace DeliveryFarmer;

public sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        new QuestService(helper, ModManifest, Monitor).Register();
    }
}

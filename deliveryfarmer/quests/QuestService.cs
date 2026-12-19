namespace DeliveryFarmer.Quests;

using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewModdingAPI.Utilities;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Quests;

internal sealed class QuestService
{
    private readonly PerScreen<QuestJournal?> journals = new PerScreen<QuestJournal?>(() => null);
    private readonly string modId;
    private readonly QuestLifecycle lifecycle;
    private readonly QuestAssetEditor assets;

    internal QuestService(string modId, QuestLifecycle lifecycle, QuestAssetEditor assets)
    {
        this.modId = modId;
        this.lifecycle = lifecycle;
        this.assets = assets;
    }

    internal void Register(IModEvents events)
    {
        events.Content.AssetRequested += assets.OnAssetRequested;
        events.GameLoop.DayStarted += OnDayStarted;
        events.GameLoop.DayEnding += OnDayEnding;
        events.GameLoop.ReturnedToTitle += OnReturnedToTitle;
        events.Display.MenuChanged += OnMenuChanged;
    }

    [EventPriority(EventPriority.Low)]
    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        QuestJournal journal = journals.Value ?? new QuestJournal(Game1.player, modId);
        if (!lifecycle.TryStartDay(journal, Game1.Date))
        {
            return;
        }

        if (journals.Value is null)
        {
            journals.Value = journal;
            journal.Player.mailReceived.OnValueAdded += OnMailReceived;
        }
    }

    private void OnReturnedToTitle(object? sender, ReturnedToTitleEventArgs e)
    {
        if (journals.Value is QuestJournal journal)
        {
            journal.Player.mailReceived.OnValueAdded -= OnMailReceived;
            journals.Value = null;
        }
    }

    private void OnMailReceived(string mailId)
    {
        if (journals.Value is QuestJournal journal)
        {
            lifecycle.ReceiveMail(journal, mailId, Game1.Date.TotalDays);
        }
    }

    internal string GetQuestDescription(string questId, string description)
    {
        return (
            this.journals.Value is QuestJournal journal
            ? lifecycle.GetDescription(journal, questId, description, Game1.Date.TotalDays)
            : description);
    }


    internal bool TryPayNpc(Quest entry, NPC npc, bool probe) =>
        journals.Value is QuestJournal journal && journal.Player == Game1.player
            && lifecycle.TryPayNpc(journal, entry, npc, probe);

    internal void OnQuestCompleted(string questId)
    {
        if (this.journals.Value is QuestJournal journal)
        {
            lifecycle.CompleteQuest(journal, questId);
        }
    }

    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        if (journals.Value is QuestJournal journal)
        {
            lifecycle.EndDay(journal, Game1.Date.TotalDays);
        }
    }

    private void OnMenuChanged(object? sender, MenuChangedEventArgs e)
    {
        if (!Context.IsWorldReady || this.journals.Value is null)
        {
            return;
        }

        if (e.NewMenu is not DialogueBox dialogue)
        {
            return;
        }

        if (dialogue.characterDialogue?.speaker?.Name is string name)
        {
            this.lifecycle.TalkTo(this.journals.Value, name);
        }

        // TODO: this needs to get implemented still
        if (dialogue.isQuestion && Game1.currentLocation?.lastQuestionKey == "Sleep")
        {
        }
    }
}

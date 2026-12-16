/*
This file allows me to cleanly add quests and bind mail logic to it without repeating code. 
So now I can have a direct overview of ALL mails and quests and triggers etc without having to worry about implementing logic per item.
*/

namespace DeliveryFarmer.Quests;

using System.Collections;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Quests;


internal sealed class QuestService
{
    private readonly IModHelper helper;
    private readonly IManifest manifest;
    private readonly IMonitor monitor;
    private bool returningToTitle;

    internal QuestService(IModHelper helper, IManifest manifest, IMonitor monitor)
    {
        this.helper = helper;
        this.manifest = manifest;
        this.monitor = monitor;
    }

    internal void Register()
    {
        helper.Events.Content.AssetRequested += OnAssetRequested;
        helper.Events.GameLoop.DayStarted += OnDayStarted;
        helper.Events.GameLoop.DayEnding += OnDayEnding;
        helper.Events.GameLoop.OneSecondUpdateTicked += OnOneSecondUpdateTicked;
        helper.Events.GameLoop.SaveLoaded += (_, _) => returningToTitle = false;
        helper.Events.Display.MenuChanged += OnMenuChanged;
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("DIGUS.MailFrameworkMod/MailData"))
        {
            e.Edit(AttachMailQuests, AssetEditPriority.Late);
            return;
        }

        if (!e.NameWithoutLocale.IsEquivalentTo("Data/Quests"))
        {
            return;
        }

        e.Edit(asset =>
        {
            IDictionary<string, string> data = asset.AsDictionary<string, string>().Data;
            foreach (QuestDefinition quest in QuestCatalog.All)
            {
                data[quest.Id] = ToGameData(quest);
            }
        });
    }

    // The whole point of this is to attach the quest to the letter without having to modify the letter itself, meaning the quest will be owned by QuestCatalog rather than the letter json.
    private void AttachMailQuests(IAssetData asset)
    {
        IDictionary letters = (IDictionary)asset.Data;
        foreach (QuestDefinition quest in QuestCatalog.All)
        {
            if (quest.Start is not AfterMailRead mail)
            {
                continue;
            }

            if (letters[mail.MailId] is not object letter)
            {
                monitor.LogOnce($"Missing letter '{mail.MailId}' for quest '{quest.Id}'.", LogLevel.Warn);
                continue;
            }

            IReflectedField<string> field = helper.Reflection.GetField<string>(letter, "Text");
            string text = field.GetValue();
            string command = $"%item quest {quest.Id} true %%";
            // MFM can reuse the same letter objects when the asset reloads.
            if (!text.Contains(command, StringComparison.Ordinal))
            {
                field.SetValue($"{text} {command}");
            }
        }
    }

    private static string ToGameData(QuestDefinition quest) => quest.Goal switch
    {
        TalkToNpc => $"Basic/{quest.Title}/{quest.Description}/{quest.Objective}/null/-1/0/-1/false",
        DeliverItem goal => $"ItemDelivery/{quest.Title}/{quest.Description}/{quest.Objective}/{goal.NpcName} {goal.ItemId} {goal.Count}/-1/0/-1/false/{goal.Reaction}",
        _ => throw new NotSupportedException($"Unsupported quest goal for {quest.Id}")
    };

    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        // Stardew checks NOQUEST_ before auto-accepting an attached quest.
        foreach (QuestDefinition quest in QuestCatalog.All)
        {
            if (quest.Start is AfterMailRead && (HasStartedQuest(quest) || IsPastDeadline(quest)))
            {
                Game1.player.mailReceived.Add("NOQUEST_" + quest.Id);
            }
        }

        CheckQuests();
    }

    private static bool IsPastDeadline(QuestDefinition quest) =>
        quest.Deadline?.LastDay is OnDate date
        && Game1.Date.TotalDays > new WorldDate(date.Year, date.Season, date.Day).TotalDays;

    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        foreach (QuestDefinition quest in QuestCatalog.All)
        {
            if (quest.Deadline is null || !HasStartedQuest(quest) || HasCompletedQuest(quest))
            {
                continue;
            }

            string failedFlag = $"{manifest.UniqueID}/QuestFailed/{quest.Id}";
            if (Game1.player.modData.ContainsKey(failedFlag))
            {
                continue;
            }
            OnDate lastDay = quest.Deadline.LastDay;
            WorldDate dueDate = new WorldDate(lastDay.Year, lastDay.Season, lastDay.Day);
            if (Game1.Date.TotalDays == dueDate.TotalDays)
            {
                quest.Deadline.OnMissed(quest);
                Game1.player.modData[failedFlag] = "true";
            }
        }
    }

    private void OnOneSecondUpdateTicked(object? sender, OneSecondUpdateTickedEventArgs e)
    {
        if (Context.IsWorldReady)
        {
            CheckQuests();
        }
    }

    private void CheckQuests()
    {
        if (returningToTitle)
        {
            return;
        }

        foreach (QuestDefinition quest in QuestCatalog.All)
        {
            CheckDeadline(quest);
            if (returningToTitle)
            {
                return;
            }
        }

        CheckQuestStarts();
        UpdateDeadlineDescriptions();
    }

    private static void UpdateDeadlineDescriptions()
    {
        foreach (QuestDefinition definition in QuestCatalog.All)
        {
            if (definition.Deadline is null)
            {
                continue;
            }

            Quest? activeQuest = Game1.player.questLog.FirstOrDefault(quest => quest.id.Value == definition.Id);
            if (activeQuest is null || activeQuest.completed.Value)
            {
                continue;
            }

            OnDate lastDay = definition.Deadline.LastDay;
            int daysRemaining = new WorldDate(lastDay.Year, lastDay.Season, lastDay.Day).TotalDays
                - Game1.Date.TotalDays + 1;
            if (daysRemaining < 1)
            {
                continue;
            }

            // An aspect of this mod is being able to perform your tasks on time, therefore I thought it to be neccesary the player always knows how long they have left.
            // The quest description gets dynamically updated to reflect the remaining days.
            string countdown = daysRemaining == 1
                ? "Final day to complete this quest."
                : $"{daysRemaining} days left.";
            string description = $"{definition.Description}\n\n{countdown}";

            // Reading once initializes the game's lazy quest description before replacing it.
            _ = activeQuest.questDescription;
            if (activeQuest.questDescription != description)
            {
                activeQuest.questDescription = description;
            }
        }
    }

    private void CheckDeadline(QuestDefinition quest)
    {
        if (quest.Deadline is null || !IsPastDeadline(quest))
        {
            return;
        }

        string failedFlag = $"{manifest.UniqueID}/QuestFailed/{quest.Id}";

        if (!HasStartedQuest(quest))
        {
            return;
        }

        if (!Game1.player.modData.ContainsKey(failedFlag))
        {
            if (HasCompletedQuest(quest))
            {
                return;
            }

            quest.Deadline.OnMissed(quest);
            Game1.player.modData[failedFlag] = "true";
        }

        // This locks the player out of their save starting the next day after the deadline has passed
        // However I might change this into like an even that plays every time they load the save and then locks them out
        if (quest.Deadline.LockOutAfterMissed)
        {
            returningToTitle = true;
            Consequences.LockOutOfSave();
        }
    }

    private bool HasCompletedQuest(QuestDefinition quest)
    {
        Quest? journalEntry = Game1.player.questLog.FirstOrDefault(entry => entry.id.Value == quest.Id);
        if (journalEntry is not null)
        {
            return journalEntry.completed.Value;
        }

        string startedFlag = $"{manifest.UniqueID}/QuestStarted/{quest.Id}";
        return Game1.player.modData.ContainsKey(startedFlag);
    }

    private bool HasStartedQuest(QuestDefinition quest)
    {
        string startedFlag = $"{manifest.UniqueID}/QuestStarted/{quest.Id}";
        return Game1.player.modData.ContainsKey(startedFlag);
    }

    private void CheckQuestStarts()
    {
        foreach (QuestDefinition quest in QuestCatalog.All)
        {
            if (HasStartedQuest(quest) || Game1.player.modData.ContainsKey($"{manifest.UniqueID}/QuestFailed/{quest.Id}")
                || IsPastDeadline(quest))
            {
                continue;
            }

            // The letter can add the quest before MFM records the letter as read.
            if (quest.Start is AfterMailRead && Game1.player.hasQuest(quest.Id))
            {
                RecordQuestStart(quest);
                continue;
            }

            bool ready = quest.Start switch
            {
                OnDate date => Game1.year == date.Year && Game1.currentSeason == date.Season && Game1.dayOfMonth == date.Day,
                AfterMailRead mail => IsMailReady(quest.Id, mail),
                _ => false
            };

            if (!ready)
            {
                continue;
            }

            Game1.player.addQuest(quest.Id);
            if (Game1.player.hasQuest(quest.Id))
            {
                RecordQuestStart(quest);
            }
            else
            {
                monitor.LogOnce($"Could not start quest {quest.Id}. Check its Data/Quests entry.", LogLevel.Warn);
            }
        }
    }

    private void RecordQuestStart(QuestDefinition quest)
    {
        Game1.player.modData[$"{manifest.UniqueID}/QuestStarted/{quest.Id}"] = "true";
        if (quest.Start is AfterMailRead)
        {
            Game1.player.mailReceived.Add("NOQUEST_" + quest.Id);
        }
        monitor.Log($"Started quest {quest.Id}.", LogLevel.Debug);
    }

    private bool IsMailReady(string questId, AfterMailRead mail)
    {
        if (Game1.player.mailReceived.Contains(mail.MailId))
        {
            return true;
        }

        if (!mail.StartNextDayIfUnread)
        {
            return false;
        }

        // Mail Framework Mod adds this flag when the unread letter enters the mailbox.
        string availableFlag = $"{manifest.UniqueID}/MailAvailable/{questId}";
        if (!Game1.player.modData.TryGetValue(availableFlag, out string? availableDay))
        {
            if (!Game1.player.mailReceived.Contains(mail.MailId + "::Valid"))
            {
                return false;
            }

            availableDay = Game1.Date.TotalDays.ToString();
            Game1.player.modData[availableFlag] = availableDay;
        }

        return int.TryParse(availableDay, out int firstDay) && Game1.Date.TotalDays > firstDay;
    }

    private void OnMenuChanged(object? sender, MenuChangedEventArgs e)
    {
        if (!Context.IsWorldReady)
        {
            return;
        }

        if (e.NewMenu is LetterViewerMenu { isFromCollection: false } && !returningToTitle)
        {
            CheckQuestStarts();
        }

        if (e.NewMenu is not DialogueBox dialogue)
        {
            return;
        }

        string? speakerName = dialogue.characterDialogue?.speaker?.Name;
        if (speakerName is null)
        {
            return;
        }

        foreach (QuestDefinition quest in QuestCatalog.All)
        {
            if (quest.Goal is TalkToNpc goal
                && goal.NpcName == speakerName
                && Game1.player.questLog.Any(active => active.id.Value == quest.Id))
            {
                Game1.player.completeQuest(quest.Id);
            }
        }
    }
}

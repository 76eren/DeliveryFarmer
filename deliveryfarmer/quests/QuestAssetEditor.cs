namespace DeliveryFarmer.Quests;

using System.Collections;
using StardewModdingAPI;
using StardewModdingAPI.Events;

internal sealed class QuestAssetEditor
{
    private readonly QuestIndex index;
    private readonly IReflectionHelper reflection;
    private readonly IMonitor monitor;

    internal QuestAssetEditor(QuestIndex index, IReflectionHelper reflection, IMonitor monitor)
    {
        this.index = index;
        this.reflection = reflection;
        this.monitor = monitor;
    }

    internal void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        if (e.NameWithoutLocale.IsEquivalentTo("DIGUS.MailFrameworkMod/MailData"))
        {
            e.Edit(asset =>
            {
                IDictionary letters = (IDictionary)asset.Data;
                AttachMailQuests(letters);
                ConfigureFailureMail(letters);
            }, AssetEditPriority.Late);
            return;
        }

        if (!e.NameWithoutLocale.IsEquivalentTo("Data/Quests"))
        {
            return;
        }

        e.Edit(asset =>
        {
            IDictionary<string, string> data = asset.AsDictionary<string, string>().Data;
            foreach (QuestDefinition quest in index.All)
            {
                data[quest.Id] = ToGameData(quest);
            }
        });
    }

    // Keep quest IDs out of mail.json by attaching the catalogue's quests at load time.
    private void AttachMailQuests(IDictionary letters)
    {
        foreach (IGrouping<string, QuestDefinition> group in index.ByMail)
        {
            if (letters[group.Key] is not object letter)
            {
                monitor.LogOnce($"Missing quest letter '{group.Key}'.", LogLevel.Warn);
                continue;
            }

            IReflectedField<string> field = reflection.GetField<string>(letter, "Text");
            string original = field.GetValue();
            string text = original;
            foreach (QuestDefinition quest in group)
            {
                string command = $"%item quest {quest.Id} true %%";
                // MFM can reuse the same letter objects when the asset reloads.
                if (!text.Contains(command, StringComparison.Ordinal))
                {
                    text += $" {command}";
                }
            }

            if (text != original)
            {
                field.SetValue(text);
            }
        }
    }

    private void ConfigureFailureMail(IDictionary letters)
    {
        foreach (SendMail mail in index.FailureMails)
        {
            if (letters[mail.MailId] is not object letter)
            {
                monitor.LogOnce($"Missing quest failure letter '{mail.MailId}'.", LogLevel.Warn);
                continue;
            }

            string flag = mail.ScheduleFlag;
            AddMailFlag(letter, "MailReceived", flag);
            AddMailFlag(letter, "MailReceivedToRemove", flag);
            reflection.GetField<bool>(letter, "RequireAllMailReceived").SetValue(true);
        }
    }

    private void AddMailFlag(object letter, string fieldName, string flag)
    {
        IReflectedField<List<string>> field = reflection.GetField<List<string>>(letter, fieldName);
        List<string>? flags = field.GetValue();
        if (flags is null)
        {
            field.SetValue(new List<string> { flag });
        }
        else if (!flags.Contains(flag))
        {
            flags.Add(flag);
        }
    }

    private static string ToGameData(QuestDefinition quest) => quest.Goal switch
    {
        TalkToNpc or PayNpc => $"Basic/{quest.Title}/{quest.Description}/{quest.Objective}/null/-1/0/-1/false",
        DeliverItem goal => $"ItemDelivery/{quest.Title}/{quest.Description}/{quest.Objective}/{goal.NpcName} {goal.ItemId} {goal.Count}/-1/0/-1/false/{goal.Reaction}",
        _ => throw new NotSupportedException($"Unsupported quest goal for {quest.Id}")
    };
}

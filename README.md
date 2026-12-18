# Delivery Farmer

This Stardew Valley mod starts timed delivery quests from NPC mail.The mod is revolved around being difficult and finishing a bunch of quests within a limited timeframe, with concequences when failed such as being locked out of your save file.

Build the mod with:

```powershell
dotnet build .\deliveryfarmer\deliveryfarmer.csproj
```

# Roadmap

This mod is still in early development, in fact there is not even a roadmap currently. Work in progress!

# Requirements

This mod has a dependency on the following mods:

- [SMAPI](https://github.com/pathoschild/SMAPI)
- [Mail Framework Mod](https://github.com/Digus/StardewValleyMods/tree/master/MailFrameworkMod)
- [Content Patcher](https://github.com/Pathoschild/StardewMods/tree/develop/ContentPatcher)

# Quest logic

Currently quests are triggered via mail. A quest (may) have a deadline. If it does there (may) be a punishment tied to said deadline. So both are optional.
However right now a quest only starts iff you actually read the mail, I have implemented a feature in which a quest automatically starts the next day if the mail remains unread.
This does fix the issue, leaving only one problem which is that there are quests that need to be finished the same way. To make sure those cannot be skipped they are explicitely checked at the end of the day.

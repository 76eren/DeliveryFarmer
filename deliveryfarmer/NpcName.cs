namespace DeliveryFarmer;

internal enum NpcName
{
    Abigail,
    Alex,
    Caroline,
    Clint,
    Demetrius,
    Elliott,
    Emily,
    Evelyn,
    George,
    Grandpa,
    Gunther,
    Gus,
    Haley,
    Harvey,
    Jas,
    Jodi,
    Kent,
    Krobus,
    Leah,
    Leo,
    Lewis,
    Linus,
    Marnie,
    Maru,
    Pam,
    Penny,
    Pierre,
    Robin,
    Sam,
    Sandy,
    Sebastian,
    Shane,
    Vincent,
    Willy,
    Wizard,
}

internal static class NpcNameExtensions
{
    internal static string ToId(this NpcName npc)
    {
        return npc.ToString();
    }
}

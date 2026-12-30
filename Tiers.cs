using System;
using System.Linq;
using Stunlock.Core;
using Unity.Mathematics;

namespace Slingshot;

internal sealed record Ammo(string Name, PrefabGUID Item, float Cooldown, float3 Color);

internal sealed record Ingredient(int Amount, string Name, PrefabGUID Item);

// Cost is what the player pays to reach the tier
internal sealed record Tier(Ammo Ammo, float PhysicalPower, float WeaponLevel, Ingredient[] Cost)
{
    internal string CostText => string.Join(", ", Cost.Select(cost => $"{cost.Amount} {cost.Name}"));
}

internal static class Tiers
{
    private static readonly PrefabGUID Stone = new(-1531666018);
    private static readonly PrefabGUID CopperIngot = new(-1237019921);
    private static readonly PrefabGUID IronIngot = new(-1750550553);
    private static readonly PrefabGUID DarkSilverIngot = new(-762000259);
    private static readonly PrefabGUID EmberGlass = new(-1715039285);
    private static readonly PrefabGUID Plank = new(-1017402979);
    private static readonly PrefabGUID ReinforcedPlank = new(-1397591435);

    // Each tier has the power, the level and the recipe of the crossbow named above it, without the previous crossbow
    internal static readonly Tier[] All =
    {
        // Bone
        new(Shot("stones", Stone), 5.058582f, 10f, Array.Empty<Ingredient>()),
        // Reinforced bone
        new(Shot("stone bricks", new(1788016417)), 6.5459127f, 20f, new Ingredient[]
        {
            new(4, "planks", Plank),
            new(128, "stones", Stone)
        }),
        // Copper
        new(Shot("copper ore", new(-1805325497)), 8.487997f, 30f, new Ingredient[]
        {
            new(16, "copper ingots", CopperIngot),
            new(8, "planks", Plank)
        }),
        // Merciless copper
        new(Shot("copper ingots", CopperIngot), 10.910838f, 40f, new Ingredient[]
        {
            new(2, "crude topaz", new(867351268)),
            new(12, "whetstones", new(1252507075)),
            new(4, "leather", new(-1907572080))
        }),
        // Iron
        new(Shot("iron ore", new(1332980397)), 13.840439f, 50f, new Ingredient[]
        {
            new(12, "iron ingots", IronIngot),
            new(8, "planks", Plank)
        }),
        // Merciless iron
        new(Shot("iron ingots", IronIngot), 17.302807f, 60f, new Ingredient[]
        {
            new(1, "regular topaz", new(-2118441460)),
            new(4, "greater blood essence", new(271594022)),
            new(4, "reinforced planks", ReinforcedPlank)
        }),
        // Dark silver
        new(Shot("silver ore", new(1686577386)), 24.329535f, 76.67f, new Ingredient[]
        {
            new(12, "dark silver ingots", DarkSilverIngot),
            new(8, "reinforced planks", ReinforcedPlank),
            new(1, "primal blood essence", new(1566989408))
        }),
        // Sanguine
        new(Shot("dark silver ingots", DarkSilverIngot), 29.339941f, 86.67f, new Ingredient[]
        {
            new(1, "flawless topaz", new(-2051574178)),
            new(12, "gold ingots", new(-1027710236))
        }),
        // Shadow matter
        new(Shot("emery", new(-1578565561)), 31.07622f, 90f, new Ingredient[]
        {
            new(24, "dark silver ingots", DarkSilverIngot),
            new(12, "reinforced planks", ReinforcedPlank)
        }),
        // Legendary: this crossbow has no recipe, so the cost is ours
        new(Shot("ember glass", EmberGlass), 33.7f, 100f, new Ingredient[]
        {
            new(16, "ember glass", EmberGlass)
        })
    };

    private static Ammo Shot(string name, PrefabGUID item) => new(name, item, 0f, new float3(0.8f, 0.8f, 0.8f));
}

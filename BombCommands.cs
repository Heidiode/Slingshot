using System.Linq;
using ProjectM;
using ProjectM.Network;
using Stunlock.Core;
using Unity.Entities;
using VampireCommandFramework;
using ProjectM.Scripting;

namespace BombMod;

internal static class BombCommands
{
    // AB_Bandit_StickyBomb_AbilityGroup
    internal static readonly PrefabGUID StickyBomb = new(1479036818);

    // Item_Building_Explosives_T01
    private static readonly PrefabGUID BombAmmo = new(1779299585);

    private static World Server => World.s_AllWorlds.ToArray().First(world => world.Name == "Server");

    internal static ServerGameManager GameManager =>
        Server.GetExistingSystemManaged<ServerScriptMapper>().GetServerGameManager();

    internal static bool TryConsumeAmmo(EntityManager entityManager, Entity character)
    {
        return InventoryUtilities.TryGetInventoryEntity(entityManager, character, out Entity inventory)
            && GameManager.GetInventoryItemCount(inventory, BombAmmo) > 0
            && GameManager.TryRemoveInventoryItem(inventory, BombAmmo, 1);
    }

    internal static bool HasAmmo(EntityManager entityManager, Entity character)
    {
        return InventoryUtilities.TryGetInventoryEntity(entityManager, character, out Entity inventory)
            && GameManager.GetInventoryItemCount(inventory, BombAmmo) > 0;
    }

    // Test helper, remove before release
    [Command("giveammo", description: "Give yourself bombs")]
    public static void GiveAmmo(ChatCommandContext ctx, int amount = 5)
    {
        GameManager.TryAddInventoryItem(ctx.Event.SenderCharacterEntity, BombAmmo, amount);
    }

    // Test helper, remove before release
    [Command("giveweapon", description: "Give yourself the bomb weapon")]
    public static void GiveWeapon(ChatCommandContext ctx)
    {
        GameManager.TryAddInventoryItem(ctx.Event.SenderCharacterEntity, BombWeaponPatch.BombWeapon, 1);
    }
}
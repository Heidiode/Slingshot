using System.Collections.Generic;
using System.Linq;
using ProjectM;
using ProjectM.Scripting;
using Stunlock.Core;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Slingshot;

internal sealed record Ammo(PrefabGUID Item, string EmptyMessage, float Cooldown, float3 Color);

internal static class Slingshot
{
    // Item_Weapon_Crossbow_T01_Bone
    internal static readonly PrefabGUID Weapon = new(-20041991);

    // AB_Vampire_Crossbow_Primary_Group and its mounted version
    private static readonly PrefabGUID Shot = new(1070827786);
    private static readonly PrefabGUID MountedShot = new(-187744612);

    // AB_Bandit_StickyBomb_AbilityGroup
    internal static readonly PrefabGUID StickyBomb = new(1479036818);

    // Item_Ingredient_Stone
    internal static readonly Ammo Stone = new(new(-1531666018), "You have no stones left", 0f, new(0.8f, 0.8f, 0.8f));

    // Item_Building_Explosives_T01
    internal static readonly Ammo Bomb = new(new(1779299585), "You have no bombs left", 5f, new(1f, 0.5f, 0.1f));

    // SCT_Type_Generic
    private static readonly PrefabGUID FloatingText = new(-1687715009);

    // Game text "{value}"
    private static readonly AssetGuid ValueText = AssetGuid.FromString("086bfebd-8249-4927-9ec6-d798613d4b24");

    private static readonly Dictionary<PrefabGUID, Ammo> AmmoByAbility = new()
    {
        [Shot] = Stone,
        [MountedShot] = Stone,
        [StickyBomb] = Bomb
    };

    private static World Server => World.s_AllWorlds.ToArray().First(world => world.Name == "Server");

    internal static ServerGameManager GameManager =>
        Server.GetExistingSystemManaged<ServerScriptMapper>().GetServerGameManager();

    internal static bool IsHeldBy(EntityManager entityManager, Entity character)
    {
        if (!entityManager.HasComponent<PlayerCharacter>(character)) return false;

        var weapon = entityManager.GetComponentData<Equipment>(character).WeaponSlot.SlotEntity._Entity;
        return entityManager.Exists(weapon) && entityManager.GetComponentData<PrefabGUID>(weapon) == Weapon;
    }

    internal static bool TryGetAmmo(EntityManager entityManager, Entity character, PrefabGUID ability, out Ammo ammo)
    {
        return AmmoByAbility.TryGetValue(ability, out ammo) && IsHeldBy(entityManager, character);
    }

    internal static bool HasAmmo(EntityManager entityManager, Entity character, Ammo ammo)
    {
        return InventoryUtilities.TryGetInventoryEntity(entityManager, character, out Entity inventory)
            && GameManager.GetInventoryItemCount(inventory, ammo.Item) > 0;
    }

    internal static void ConsumeAmmo(EntityManager entityManager, Entity character, Ammo ammo)
    {
        if (InventoryUtilities.TryGetInventoryEntity(entityManager, character, out Entity inventory)
            && GameManager.TryRemoveInventoryItem(inventory, ammo.Item, 1))
            ShowAmmoLost(entityManager, character, ammo);
    }

    private static void ShowAmmoLost(EntityManager entityManager, Entity character, Ammo ammo)
    {
        var commands = Server.GetExistingSystemManaged<EndSimulationEntityCommandBufferSystem>().CreateCommandBuffer();
        var position = entityManager.GetComponentData<Translation>(character).Value;
        var user = entityManager.GetComponentData<PlayerCharacter>(character).UserEntity;

        ScrollingCombatTextMessage.Create(entityManager, commands, ValueText, position, ammo.Color, character, -1f, FloatingText, user);
    }
}
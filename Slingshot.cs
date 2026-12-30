using System.Linq;
using ProjectM;
using ProjectM.Network;
using ProjectM.Scripting;
using Stunlock.Core;
using Unity.Entities;
using Unity.Mathematics;

namespace Slingshot;

internal static class Slingshot
{
    // Item_Weapon_Crossbow_T01_Bone
    private static readonly PrefabGUID Weapon = new(-20041991);

    // AB_Vampire_Crossbow_Primary_Group and its mounted version
    private static readonly PrefabGUID Shot = new(1070827786);
    private static readonly PrefabGUID MountedShot = new(-187744612);

    // AB_Bandit_StickyBomb_AbilityGroup
    internal static readonly PrefabGUID StickyBomb = new(1479036818);

    // Item_Building_Explosives_T01
    private static readonly Ammo Bomb = new("bombs", new PrefabGUID(1779299585), 5f, new float3(1f, 0.5f, 0.1f));

    internal static World Server => World.s_AllWorlds.ToArray().First(world => world.Name == "Server");

    internal static ServerGameManager GameManager =>
        Server.GetExistingSystemManaged<ServerScriptMapper>().GetServerGameManager();

    internal static bool IsHeldBy(EntityManager entityManager, Entity character)
    {
        if (!entityManager.HasComponent<PlayerCharacter>(character)) return false;

        var weapon = entityManager.GetComponentData<Equipment>(character).WeaponSlot.SlotEntity._Entity;
        return entityManager.Exists(weapon) && entityManager.GetComponentData<PrefabGUID>(weapon) == Weapon;
    }

    // The game puts this buff on a player who takes the weapon in hand
    internal static bool IsEquipBuff(EntityManager entityManager, Entity buff, out Entity owner)
    {
        owner = Entity.Null;
        if (!entityManager.HasComponent<EntityOwner>(buff)) return false;

        owner = entityManager.GetComponentData<EntityOwner>(buff).Owner;
        if (!IsHeldBy(entityManager, owner)) return false;

        var weapon = entityManager.GetComponentData<Equipment>(owner).WeaponSlot.SlotEntity._Entity;
        return entityManager.GetComponentData<EquippableData>(weapon).BuffGuid == entityManager.GetComponentData<PrefabGUID>(buff);
    }

    internal static Progress ProgressOf(EntityManager entityManager, Entity character)
    {
        var user = entityManager.GetComponentData<PlayerCharacter>(character).UserEntity;
        return ProgressStore.Of(entityManager.GetComponentData<User>(user).PlatformId);
    }

    internal static Tier TierOf(EntityManager entityManager, Entity character)
    {
        return Tiers.All[ProgressOf(entityManager, character).Tier];
    }

    internal static bool TryGetAmmo(EntityManager entityManager, Entity character, PrefabGUID ability, out Ammo ammo)
    {
        ammo = null;
        if (!IsHeldBy(entityManager, character)) return false;

        if (ability == StickyBomb) ammo = Bomb;
        else if (ability == Shot || ability == MountedShot) ammo = TierOf(entityManager, character).Ammo;
        return ammo != null;
    }

    internal static bool HasItems(EntityManager entityManager, Entity character, PrefabGUID item, int amount)
    {
        return InventoryUtilities.TryGetInventoryEntity(entityManager, character, out Entity inventory)
            && GameManager.GetInventoryItemCount(inventory, item) >= amount;
    }

    internal static bool TryTakeItems(EntityManager entityManager, Entity character, PrefabGUID item, int amount)
    {
        return InventoryUtilities.TryGetInventoryEntity(entityManager, character, out Entity inventory)
            && GameManager.TryRemoveInventoryItem(inventory, item, amount);
    }
}

using HarmonyLib;
using ProjectM;
using Stunlock.Core;
using Unity.Collections;
using Unity.Entities;

namespace BombMod;

[HarmonyPatch(typeof(ReplaceAbilityOnSlotSystem), nameof(ReplaceAbilityOnSlotSystem.OnUpdate))]
internal static class BombWeaponPatch
{
    // Item_Weapon_Crossbow_T03_Copper
    internal static readonly PrefabGUID BombWeapon = new(-1277074895);

    private const int SlotE = 4;

    private static void Prefix(ReplaceAbilityOnSlotSystem __instance)
    {
        var entityManager = __instance.EntityManager;
        var buffs = __instance.__query_1482480545_0.ToEntityArray(Allocator.Temp);

        foreach (var buff in buffs)
        {
            if (!IsBombWeaponEquipBuff(entityManager, buff)) continue;

            entityManager.GetBuffer<ReplaceAbilityOnSlotBuff>(buff).Add(new ReplaceAbilityOnSlotBuff
            {
                Slot = SlotE,
                NewGroupId = BombCommands.StickyBomb,
                CopyCooldown = true,
                Priority = 1
            });
        }

        buffs.Dispose();
    }

    private static bool IsBombWeaponEquipBuff(EntityManager entityManager, Entity buff)
    {
        if (!entityManager.HasComponent<EntityOwner>(buff)) return false;

        var owner = entityManager.GetComponentData<EntityOwner>(buff).Owner;
        if (!entityManager.HasComponent<PlayerCharacter>(owner)) return false;

        var weapon = entityManager.GetComponentData<Equipment>(owner).WeaponSlot.SlotEntity._Entity;
        if (!entityManager.Exists(weapon)) return false;

        return entityManager.GetComponentData<PrefabGUID>(weapon) == BombWeapon
            && entityManager.GetComponentData<EquippableData>(weapon).BuffGuid == entityManager.GetComponentData<PrefabGUID>(buff);
    }
}
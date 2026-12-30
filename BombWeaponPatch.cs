using HarmonyLib;
using ProjectM;
using Unity.Collections;
using Unity.Entities;

namespace Slingshot;

// Runs when a player takes the slingshot in hand
[HarmonyPatch(typeof(ReplaceAbilityOnSlotSystem), nameof(ReplaceAbilityOnSlotSystem.OnUpdate))]
internal static class BombWeaponPatch
{
    // Q key, A on an AZERTY keyboard
    private const int SlotQ = 1;

    private static void Prefix(ReplaceAbilityOnSlotSystem __instance)
    {
        var entityManager = __instance.EntityManager;
        var buffs = __instance.__query_1482480545_0.ToEntityArray(Allocator.Temp);

        foreach (var buff in buffs)
        {
            if (!Slingshot.IsEquipBuff(entityManager, buff, out var owner)) continue;

            entityManager.GetBuffer<ReplaceAbilityOnSlotBuff>(buff).Add(new ReplaceAbilityOnSlotBuff
            {
                Slot = SlotQ,
                NewGroupId = Slingshot.StickyBomb,
                CopyCooldown = true,
                Priority = 1
            });

            ApplyTier(entityManager, buff, Slingshot.TierOf(entityManager, owner));
        }

        buffs.Dispose();
    }

    private static void ApplyTier(EntityManager entityManager, Entity buff, Tier tier)
    {
        var stats = entityManager.HasComponent<ModifyUnitStatBuff_DOTS>(buff)
            ? entityManager.GetBuffer<ModifyUnitStatBuff_DOTS>(buff)
            : entityManager.AddBuffer<ModifyUnitStatBuff_DOTS>(buff);

        // The weapon already gives the power of the first tier
        stats.Add(new ModifyUnitStatBuff_DOTS
        {
            StatType = UnitStatType.PhysicalPower,
            ModificationType = ModificationType.AddToBase,
            Value = tier.PhysicalPower - Tiers.All[0].PhysicalPower,
            Modifier = 1f,
            Id = ModificationIDs.Create().NewModificationId()
        });

        var level = entityManager.GetComponentData<WeaponLevel>(buff);
        level.Level = tier.WeaponLevel;
        entityManager.SetComponentData(buff, level);
    }
}

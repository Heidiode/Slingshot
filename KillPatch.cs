using HarmonyLib;
using ProjectM;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace Slingshot;

[HarmonyPatch(typeof(DeathEventListenerSystem), nameof(DeathEventListenerSystem.OnUpdate))]
internal static class KillPatch
{
    private static readonly float3 ExperienceColor = new(1f, 0.85f, 0.3f);

    private static void Postfix(DeathEventListenerSystem __instance)
    {
        var entityManager = __instance.EntityManager;

        var deaths = __instance._DeathEventQuery.ToComponentDataArray<DeathEvent>(Allocator.Temp);
        foreach (var death in deaths)
        {
            if (!IsEnemy(entityManager, death.Died)) continue;

            var killer = FindKiller(entityManager, death.Killer);
            if (Slingshot.IsHeldBy(entityManager, killer)) Reward(entityManager, killer, death.Died);
        }
        deaths.Dispose();
    }

    // Bosses are handled by BossPatch
    private static bool IsEnemy(EntityManager entityManager, Entity died)
    {
        return entityManager.HasComponent<UnitStats>(died)
            && entityManager.HasComponent<UnitLevel>(died)
            && entityManager.HasComponent<Movement>(died)
            && !entityManager.HasComponent<Minion>(died)
            && !entityManager.HasComponent<PlayerCharacter>(died)
            && !entityManager.HasComponent<VBloodConsumeSource>(died);
    }

    // The killer can be the player, or something the player owns
    private static Entity FindKiller(EntityManager entityManager, Entity killer)
    {
        if (entityManager.HasComponent<PlayerCharacter>(killer) || !entityManager.HasComponent<EntityOwner>(killer)) return killer;

        return entityManager.GetComponentData<EntityOwner>(killer).Owner;
    }

    internal static void Reward(EntityManager entityManager, Entity character, Entity enemy, bool isBoss = false)
    {
        var stats = entityManager.GetComponentData<UnitStats>(enemy);
        var progress = Slingshot.ProgressOf(entityManager, character);

        var levelBefore = progress.Level;
        var gained = progress.Gain(Progress.XpForKill(stats.PhysicalPower._Value + stats.SpellPower._Value, isBoss));
        if (gained <= 0f) return;

        ProgressStore.Save();
        Messages.Float(entityManager, character, Messages.ExperienceText, gained, ExperienceColor);

        if (progress.Level > levelBefore) Messages.Chat(entityManager, character, $"Slingshot level {progress.Level}!");
        if (progress.CanEvolve) Messages.Chat(entityManager, character, "Your slingshot can evolve: type .slingshot evolve");
    }
}

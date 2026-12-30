using HarmonyLib;
using ProjectM;
using Stunlock.Core;
using Unity.Collections;

namespace Slingshot;

[HarmonyPatch(typeof(AbilityRunScriptsSystem), nameof(AbilityRunScriptsSystem.OnUpdate))]
internal static class BombCastPatch
{
    private const float RefusedCooldown = 1f;

    private static void Prefix(AbilityRunScriptsSystem __instance)
    {
        var entityManager = __instance.EntityManager;

        var started = __instance._OnCastStartedQuery.ToComponentDataArray<AbilityCastStartedEvent>(Allocator.Temp);
        foreach (var cast in started)
        {
            var ability = entityManager.GetComponentData<PrefabGUID>(cast.AbilityGroup);
            if (!Slingshot.TryGetAmmo(entityManager, cast.Character, ability, out var ammo)) continue;
            if (Slingshot.HasItems(entityManager, cast.Character, ammo.Item, 1)) continue;

            Slingshot.GameManager.InterruptCast(cast.Character);
            Slingshot.GameManager.SetAbilityGroupCooldown(cast.Character, ability, RefusedCooldown);
            Messages.Chat(entityManager, cast.Character, $"You have no {ammo.Name} left");
        }
        started.Dispose();

        var thrown = __instance._OnPreCastFinishedQuery.ToComponentDataArray<AbilityPreCastFinishedEvent>(Allocator.Temp);
        foreach (var cast in thrown)
        {
            var ability = entityManager.GetComponentData<PrefabGUID>(cast.AbilityGroup);
            if (Slingshot.TryGetAmmo(entityManager, cast.Character, ability, out var ammo)
                && Slingshot.TryTakeItems(entityManager, cast.Character, ammo.Item, 1))
                Messages.Float(entityManager, cast.Character, Messages.ValueText, -1f, ammo.Color);
        }
        thrown.Dispose();

        var ended = __instance._OnPostCastEndedQuery.ToComponentDataArray<AbilityPostCastEndedEvent>(Allocator.Temp);
        foreach (var cast in ended)
        {
            if (cast.WasInterrupted) continue;

            var ability = entityManager.GetComponentData<PrefabGUID>(cast.AbilityGroup);
            if (Slingshot.TryGetAmmo(entityManager, cast.Character, ability, out var ammo) && ammo.Cooldown > 0f)
                Slingshot.GameManager.SetAbilityGroupCooldown(cast.Character, ability, ammo.Cooldown);
        }
        ended.Dispose();
    }
}

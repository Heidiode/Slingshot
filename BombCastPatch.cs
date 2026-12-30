using HarmonyLib;
using ProjectM;
using ProjectM.Network;
using Stunlock.Core;
using Unity.Collections;
using Unity.Entities;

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
            if (Slingshot.HasAmmo(entityManager, cast.Character, ammo)) continue;

            Slingshot.GameManager.InterruptCast(cast.Character);
            Slingshot.GameManager.SetAbilityGroupCooldown(cast.Character, ability, RefusedCooldown);
            Notify(entityManager, cast.Character, ammo.EmptyMessage);
        }
        started.Dispose();

        var thrown = __instance._OnPreCastFinishedQuery.ToComponentDataArray<AbilityPreCastFinishedEvent>(Allocator.Temp);
        foreach (var cast in thrown)
        {
            var ability = entityManager.GetComponentData<PrefabGUID>(cast.AbilityGroup);
            if (Slingshot.TryGetAmmo(entityManager, cast.Character, ability, out var ammo))
                Slingshot.ConsumeAmmo(entityManager, cast.Character, ammo);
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

    private static void Notify(EntityManager entityManager, Entity character, string text)
    {
        var userEntity = entityManager.GetComponentData<PlayerCharacter>(character).UserEntity;
        var user = entityManager.GetComponentData<User>(userEntity);
        var message = new FixedString512Bytes(text);
        ServerChatUtils.SendSystemMessageToClient(entityManager, user, ref message);
    }
}
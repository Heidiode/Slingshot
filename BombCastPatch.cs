using HarmonyLib;
using ProjectM;
using ProjectM.Network;
using Stunlock.Core;
using Unity.Collections;
using Unity.Entities;

namespace BombMod;

[HarmonyPatch(typeof(AbilityRunScriptsSystem), nameof(AbilityRunScriptsSystem.OnUpdate))]
internal static class BombCastPatch
{
    private const float CooldownSeconds = 5f;

    private static void Prefix(AbilityRunScriptsSystem __instance)
    {
        var entityManager = __instance.EntityManager;

        var started = __instance._OnCastStartedQuery.ToComponentDataArray<AbilityCastStartedEvent>(Allocator.Temp);
        foreach (var cast in started)
        {
            if (!IsPlayerBomb(entityManager, cast.Character, cast.AbilityGroup)) continue;
            if (BombCommands.HasAmmo(entityManager, cast.Character)) continue;

            BombCommands.GameManager.InterruptCast(cast.Character);
            Notify(entityManager, cast.Character, "You have no bombs left");
        }
        started.Dispose();

        var thrown = __instance._OnPreCastFinishedQuery.ToComponentDataArray<AbilityPreCastFinishedEvent>(Allocator.Temp);
        foreach (var cast in thrown)
        {
            if (IsPlayerBomb(entityManager, cast.Character, cast.AbilityGroup))
                BombCommands.TryConsumeAmmo(entityManager, cast.Character);
        }
        thrown.Dispose();

        var ended = __instance._OnPostCastEndedQuery.ToComponentDataArray<AbilityPostCastEndedEvent>(Allocator.Temp);
        foreach (var cast in ended)
        {
            if (!cast.WasInterrupted && IsPlayerBomb(entityManager, cast.Character, cast.AbilityGroup))
                BombCommands.GameManager.SetAbilityGroupCooldown(cast.Character, BombCommands.StickyBomb, CooldownSeconds);
        }
        ended.Dispose();

    }

    private static bool IsPlayerBomb(EntityManager entityManager, Entity character, Entity abilityGroup)
    {
        return entityManager.HasComponent<PlayerCharacter>(character)
            && entityManager.GetComponentData<PrefabGUID>(abilityGroup) == BombCommands.StickyBomb;
    }

    private static void Notify(EntityManager entityManager, Entity character, string text)
    {
        var userEntity = entityManager.GetComponentData<PlayerCharacter>(character).UserEntity;
        var user = entityManager.GetComponentData<User>(userEntity);
        var message = new FixedString512Bytes(text);
        ServerChatUtils.SendSystemMessageToClient(entityManager, user, ref message);
    }

    
}
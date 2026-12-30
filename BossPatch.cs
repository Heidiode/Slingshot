using System;
using System.Collections.Generic;
using HarmonyLib;
using ProjectM;
using Unity.Entities;

namespace Slingshot;

// A V Blood is won by drinking its blood, not by the killing blow
[HarmonyPatch(typeof(VBloodSystem), nameof(VBloodSystem.OnUpdate))]
internal static class BossPatch
{
    // The game reports the same boss several times in a row
    private static readonly TimeSpan RepeatDelay = TimeSpan.FromSeconds(5);
    private static readonly Dictionary<Entity, DateTime> LastReward = new();

    private static void Prefix(VBloodSystem __instance)
    {
        var entityManager = __instance.EntityManager;
        var now = DateTime.UtcNow;

        foreach (var consumed in __instance.EventList)
        {
            var player = consumed.Target;
            if (!Slingshot.IsHeldBy(entityManager, player)) continue;
            if (LastReward.TryGetValue(player, out var last) && now - last < RepeatDelay) continue;

            LastReward[player] = now;
            var bosses = __instance.World.GetExistingSystemManaged<PrefabCollectionSystem>()._PrefabGuidToEntityMap;
            KillPatch.Reward(entityManager, player, bosses[consumed.Source], isBoss: true);
        }
    }
}

using System.Linq;
using ProjectM;
using ProjectM.Network;
using Stunlock.Core;
using Unity.Entities;
using VampireCommandFramework;

namespace BombMod;

internal static class BombCommands
{
    // AB_Bandit_StickyBomb_AbilityGroup
    private static readonly PrefabGUID StickyBomb = new(1479036818);

    [Command("bomb", description: "Throw a bomb at your cursor")]
    public static void ThrowBomb(ChatCommandContext ctx)
    {
        var server = World.s_AllWorlds.ToArray().First(world => world.Name == "Server");
        var character = ctx.Event.SenderCharacterEntity;

        var castEvent = new CastAbilityServerDebugEvent
        {
            AbilityGroup = StickyBomb,
            AimPosition = new(server.EntityManager.GetComponentData<EntityInput>(character).AimPosition),
            Who = server.EntityManager.GetComponentData<NetworkId>(character)
        };
        var fromCharacter = new FromCharacter { Character = character, User = ctx.Event.SenderUserEntity };

        server.GetExistingSystemManaged<DebugEventsSystem>()
            .CastAbilityServerDebugEvent(ctx.User.Index, ref castEvent, ref fromCharacter);

        ctx.Reply("Bomb requested");
    }
}
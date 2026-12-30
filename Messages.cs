using ProjectM;
using ProjectM.Network;
using Stunlock.Core;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Slingshot;

internal static class Messages
{
    // Game text "{value}"
    internal static readonly AssetGuid ValueText = AssetGuid.FromString("086bfebd-8249-4927-9ec6-d798613d4b24");

    // Game text "{value} Experience"
    internal static readonly AssetGuid ExperienceText = AssetGuid.FromString("4210316d-23d4-4274-96f5-d6f0944bd0bb");

    // SCT_Type_Generic
    private static readonly PrefabGUID FloatingText = new(-1687715009);

    internal static void Chat(EntityManager entityManager, Entity character, string text)
    {
        var userEntity = entityManager.GetComponentData<PlayerCharacter>(character).UserEntity;
        var user = entityManager.GetComponentData<User>(userEntity);
        var message = new FixedString512Bytes(text);
        ServerChatUtils.SendSystemMessageToClient(entityManager, user, ref message);
    }

    internal static void Float(EntityManager entityManager, Entity character, AssetGuid text, float value, float3 color)
    {
        var commands = Slingshot.Server.GetExistingSystemManaged<EndSimulationEntityCommandBufferSystem>().CreateCommandBuffer();
        var position = entityManager.GetComponentData<Translation>(character).Value;
        var user = entityManager.GetComponentData<PlayerCharacter>(character).UserEntity;

        ScrollingCombatTextMessage.Create(entityManager, commands, text, position, color, character, value, FloatingText, user);
    }
}

using HarmonyLib;
using ProjectM;
using ProjectM.Network;
using Stunlock.Network;
using Unity.Collections;

namespace BombMod;

[HarmonyPatch(typeof(ServerBootstrapSystem), nameof(ServerBootstrapSystem.OnUserConnected))]
internal static class PlayerConnectedPatch
{
    private static void Postfix(ServerBootstrapSystem __instance, NetConnectionId netConnectionId)
    {
        if (!__instance._NetEndPointToApprovedUserIndex.TryGetValue(netConnectionId, out int userIndex))
            return;

        var userEntity = __instance._ApprovedUsersLookup[userIndex].UserEntity;
        var user = __instance.EntityManager.GetComponentData<User>(userEntity);

        var name = user.CharacterName.IsEmpty ? "newcomer" : user.CharacterName.ToString();
        var message = new FixedString512Bytes($"Greeting {name}!");
        ServerChatUtils.SendSystemMessageToClient(__instance.EntityManager, user, ref message);

        Plugin.Logger.LogInfo("Greeted a connected player");
    }
}
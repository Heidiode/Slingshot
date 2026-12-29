using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;

namespace BombMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
     internal static ManualLogSource Logger { get; private set; }

    public override void Load()
    {
        Logger = Log;
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
        Log.LogInfo("Hello V Rising!");
    }
}
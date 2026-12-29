using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Logging;
using HarmonyLib;
using VampireCommandFramework;

namespace BombMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("gg.deca.VampireCommandFramework")]
public class Plugin : BasePlugin
{
     internal static ManualLogSource Logger { get; private set; }

    public override void Load()
    {
        Logger = Log;
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
        CommandRegistry.RegisterAll();
        Log.LogInfo("Hello V Rising!");
    }
}
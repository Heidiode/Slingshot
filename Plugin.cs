using System.IO;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using VampireCommandFramework;

namespace Slingshot;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("gg.deca.VampireCommandFramework")]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        ProgressStore.Load(Path.Combine(Paths.ConfigPath, MyPluginInfo.PLUGIN_NAME, "progress.json"));
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
        CommandRegistry.RegisterAll();
    }
}

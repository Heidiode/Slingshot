using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace Slingshot;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        new Harmony(MyPluginInfo.PLUGIN_GUID).PatchAll();
    }
}
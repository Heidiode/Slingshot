using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace BombMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        Log.LogInfo("Hello V Rising!");
    }
}
using System.IO;
using System.Reflection;

namespace ClickThroughFix;

public static class Settings
{
    public static bool focusFollowsclick = false;

    private static string ModFolder => Path.GetDirectoryName(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
    private static string PluginData => Path.Combine(ModFolder, "PluginData");
    private static string SettingsFile => Path.Combine(PluginData, "settings.cfg");

    public static void Load()
    {
        if (!File.Exists(SettingsFile))
            return;

        ConfigNode node = ConfigNode.Load(SettingsFile);
        node?.TryGetValue("focusFollowsClick", ref focusFollowsclick);
    }

    public static void Save()
    {
        ConfigNode node = new();
        node.AddValue("focusFollowsClick", focusFollowsclick);

        Directory.CreateDirectory(PluginData);
        node.Save(SettingsFile);
    }
}

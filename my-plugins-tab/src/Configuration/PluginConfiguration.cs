using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.MyPluginsTab.Configuration
{
    public class PluginConfiguration : BasePluginConfiguration
    {
        // Address of the repository. Empty: the one this plugin comes from.
        public string Repository { get; set; } = string.Empty;
    }
}

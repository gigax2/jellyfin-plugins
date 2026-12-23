using System;
using System.Collections.Generic;
using Jellyfin.Plugin.MyPluginsTab.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.MyPluginsTab
{
    public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
    {
        public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
            : base(applicationPaths, xmlSerializer)
        {
            Instance = this;
        }

        public static Plugin? Instance { get; private set; }

        public override string Name => "My Plugins Tab";

        public override string Description => "A tab for the plugins of one repository on the dashboard's plugin page, in place of Live TV.";

        // Has to sort after 49202036-cb29-ad26-afcd-2418b03b01a2, the id Jellyfin gives to a leftover folder
        // "My Plugins Tab_...". Otherwise Jellyfin deletes this plugin at startup and keeps the leftover.
        public override Guid Id => new Guid("bd8898d3-f0f8-4e7c-b3c8-f0652db3736e");

        public IEnumerable<PluginPageInfo> GetPages() => new[]
        {
            new PluginPageInfo { Name = "MyPluginsTab", EmbeddedResourcePath = GetType().Namespace + ".Configuration.configPage.html" }
        };
    }

    public class ServiceRegistrator : IPluginServiceRegistrator
    {
        public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost) =>
            serviceCollection.AddSingleton<IStartupFilter, WebPage>();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Common.Api;
using MediaBrowser.Common.Updates;
using MediaBrowser.Controller.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.MyPluginsTab
{
    // Repository: its address, empty if none is chosen and none has this plugin. Plugins: the ids of all its plugins.
    public sealed record MyPlugins(string Repository, IReadOnlyList<Guid> Plugins);

    [ApiController]
    [Authorize(Policy = Policies.RequiresElevation)]
    [Route("MyPluginsTab")]
    public class MyPluginsController : ControllerBase
    {
        private readonly IInstallationManager _installationManager;
        private readonly IServerConfigurationManager _configurationManager;

        public MyPluginsController(IInstallationManager installationManager, IServerConfigurationManager configurationManager)
        {
            _installationManager = installationManager;
            _configurationManager = configurationManager;
        }

        [HttpGet]
        public async Task<MyPlugins> Get(CancellationToken cancellationToken)
        {
            var chosen = Plugin.Instance!.Configuration.Repository;
            if (!string.IsNullOrEmpty(chosen))
            {
                return new MyPlugins(chosen, await GetPlugins(chosen, cancellationToken).ConfigureAwait(false));
            }

            foreach (var repository in _configurationManager.Configuration.PluginRepositories)
            {
                if (!repository.Enabled || string.IsNullOrEmpty(repository.Url))
                {
                    continue;
                }

                var plugins = await GetPlugins(repository.Url, cancellationToken).ConfigureAwait(false);
                if (plugins.Contains(Plugin.Instance.Id))
                {
                    return new MyPlugins(repository.Url, plugins);
                }
            }

            return new MyPlugins(string.Empty, Array.Empty<Guid>());
        }

        private async Task<IReadOnlyList<Guid>> GetPlugins(string repository, CancellationToken cancellationToken)
        {
            var packages = await _installationManager.GetPackages(string.Empty, repository, false, cancellationToken).ConfigureAwait(false);
            return packages.Select(p => p.Id).ToArray();
        }
    }
}

# Jellyfin plugins

Plugins for Jellyfin 12.4, all in one catalog.

| | |
|---|---|
| <img src="artwork/tv-home-rows.png" width="260" alt=""> | **[TV Home Rows](tv-home-rows/README.md)**<br>Next Up shows the first unwatched episode of a show instead of skipping it, also if it is missing on the server. Recently Added shows whole shows instead of single episodes and seasons. |
| <img src="artwork/hide-tagged.png" width="260" alt=""> | **[Hide Tagged](hide-tagged/README.md)**<br>Decides by tags which albums and artists the Albums, Album Artists and Artists pages show. Goes with the Spotify playlists of the Lidarr plugin [AlbumManager](https://github.com/gigax2/AlbumManager). |
| <img src="artwork/my-plugins-tab.png" width="260" alt=""> | **[My Plugins Tab](my-plugins-tab/README.md)**<br>A tab for these plugins on the dashboard's plugin page, in place of the Live TV filter. |

## Install

1. Jellyfin → **Dashboard → Plugins → Manage Repositories** → add
   `https://raw.githubusercontent.com/gigax2/jellyfin-plugins/main/manifest.json`
2. Under **Available**, click the picture of a plugin, then **Install**.
3. Restart Jellyfin.

By hand: take the plugin's zip from the [releases](https://github.com/gigax2/jellyfin-plugins/releases). Stop
Jellyfin, delete all folders `<jellyfin config>/plugins/<plugin name>_...`, unpack the zip into
`<jellyfin config>/plugins/<plugin name>_<version>/` and start Jellyfin.

## Build and release

`./build.sh <plugin>` builds a plugin into `<plugin>/dist/`, for example `./build.sh tv-home-rows`.

To release one, push a tag with its folder name and version, like `tv-home-rows-v1.0.3.0`. GitHub builds it, publishes
the release and adds it to the catalog, `manifest.json` on `main`.

A new plugin needs a folder with `src/`, a picture in `artwork/` and an entry in `manifest.json`:

- The folder is the plugin's name in lower case with dashes.
- `"category": "gigax2"` puts it on the My plugins tab.
- Jellyfin loads a picture only once per plugin version, so a changed one needs a new file name.
- The plugin's id has to sort after the id Jellyfin makes from its name (the MD5 of the UTF-16 name, as a GUID).
  Otherwise Jellyfin can delete the plugin at startup if an update or uninstall left an empty folder behind.

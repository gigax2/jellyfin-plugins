# My Plugins Tab

A Jellyfin plugin for the dashboard's plugin page: a **My plugins** tab that shows only the plugins of one repository,
for example your own, in place of the **Live TV** filter. Built for Jellyfin 12.4.

- It works together with All / Available / Installed and the search, and stays selected when the page is reloaded.
- The plugins are also still listed in their own categories, and Live TV plugins under All.

## Install

[As described here](../README.md#install). Reload the page in the browser after the restart.

## Choose your repository

1. Add your repository under **Dashboard → Plugins → Manage Repositories**, if it is not there yet.
2. **Dashboard → Plugins → My Plugins Tab → Settings**: choose it and save.

Until you choose one, the tab shows the plugins of the repository that My Plugins Tab itself comes from.

## How it works

Jellyfin's plugin page has fixed filters, and Custom CSS does not apply in the dashboard. So the plugin adds
`src/tab.js` to the web app's page while the server sends it (`src/WebPage.cs`); no file of Jellyfin's is changed.
The script puts the tab into the row of filters. It asks the server which plugins are in the chosen repository
(`src/MyPluginsController.cs`) and hides the others while the tab is selected. If a Jellyfin upgrade changes the
number of filters, the script does nothing and the page is as before.

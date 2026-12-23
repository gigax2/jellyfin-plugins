# My Plugins Tab

A Jellyfin plugin for the dashboard's plugin page: a **My plugins** tab that shows only gigax2's plugins, in place
of the **Live TV** filter. Built for Jellyfin 12.4.

- It works together with All / Available / Installed, and stays selected when the page is reloaded.
- Live TV plugins are still listed under All.
- A plugin belongs to the tab if its catalog entry has `"category": "gigax2"`. For your own plugins, change
  `CATEGORY` in `src/tab.js`.

## Install

[As described here](../README.md#install). Reload the page in the browser after the restart.

## How it works

Jellyfin's plugin page has fixed filters, and Custom CSS does not apply in the dashboard. So the plugin adds
`src/tab.js` to the web app's page while the server sends it (`src/WebPage.cs`); no file of Jellyfin's is changed.
The script puts the tab into the row of filters and lets the page do the filtering, through the category in its
address. If a Jellyfin upgrade changes the number of filters, the script does nothing and the page is as before.

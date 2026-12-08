# YouTube Archivar for Jellyfin

<img src="images/archivar.svg" width="64" height="64" alt="">

YouTube Archivar for Jellyfin shows your YouTube Archivar library in Jellyfin: channels become shows, videos become episodes, and publication years become seasons. The plugin only reads metadata and artwork. It never changes watch history, playlists or anything on the server.

## Requirements

- Jellyfin 12.4 (the plugin targets ABI 12.4.0.0).
- A YouTube Archivar server and an API token from its settings.
- Jellyfin access to the server's media folder, which stores each video as `<channel_id>/<video_id>.mp4`. The plugin finds channels and videos by these folder and file names.

## Install

In Jellyfin, open Dashboard → Plugins → Repositories and add this repository URL:

`https://raw.githubusercontent.com/felixfoertsch/jellyfin-yt-archivar/jellyfin-catalog/manifest.json`

Install YouTube Archivar from the catalog and restart Jellyfin when it asks you to. If the download fails, retry later.

## Configure

1. Add a Shows library over the server's media folder.
2. Open Dashboard → Plugins → YouTube Archivar.
3. Enter the library name exactly as Jellyfin shows it, the server URL and your API token, then save. The providers only act on items in this library.
4. In the library settings, turn on the YouTube Archivar metadata and image providers for shows and episodes. Turn off other providers if you do not want their metadata.
5. Refresh the library's metadata.

The settings page also sets the maximum description length (500 characters by default) and the episode numbering. By default, episodes are numbered by publication date, for example 20250804 for a video published on 2025-08-04, so each season stays in chronological order. Without numbering, Jellyfin orders the episodes.

Use an `https://` server URL. A URL without a scheme is treated as `http://`, which sends the API token and metadata unencrypted over the network.

## Update

Jellyfin offers new versions from the same repository URL; install them and restart Jellyfin. Saved settings carry over, including a server URL and API token that earlier releases saved under former names. Saving the settings page writes them under the current names.

## Uninstall and rollback

To uninstall, open Dashboard → Plugins → YouTube Archivar, choose Uninstall and restart Jellyfin.

The catalog lists only the newest version. To be able to roll back, back up the plugin's folder and configuration and keep the previous release's `jellyfin-yt-archivar.zip` before you update. To roll back, stop Jellyfin and restore the previous plugin and configuration. Releases of the predecessor plugin from before it became metadata-only, such as v1.4.5, can synchronize watch progress and playlists; if you restore one of them, turn off its synchronization settings before you start Jellyfin. Then start Jellyfin again. Do not reset user history or playlists as part of a rollback.

## Privacy and network connections

The plugin connects only to the configured server URL. For items in the configured library, it reads channel and video details from `api/channel/<channel_id>/` and `api/video/<video_id>/`, and artwork from `media/thumb/`. Every request is a read-only GET that carries the API token in the `Authorization` header. The plugin sends nothing else from Jellyfin, such as watch history, to the server.

The plugin refuses redirects, requests outside the configured server URL, and artwork from other hosts or unknown paths, so the API token never leaves the server URL and never appears in an image URL.

Jellyfin stores the API token in plain text in the plugin's configuration file and returns it to the settings page, so Jellyfin administrators can read it.

## Support

Report problems in the [issue tracker](https://foerge.de/felixfoertsch/jellyfin-yt-archivar/issues).

## Development

The plugin targets .NET 10 (`net10.0`) and Jellyfin 12.4.0; CI uses the .NET SDK 10.0.400. Run these checks before you send a change:

```
python3 scripts/test-release.py
dotnet build YouTubeArchivar.sln -c Release
dotnet run --file scripts/test-configuration.cs -c Release
```

Each push to `main` runs `.gitea/workflows/release.yaml`, which runs these checks and builds a release with `scripts/release.py`. Each release is tagged `vYYYY.MM.DD.<run ID>`, with the build date and the workflow run ID. Jellyfin shows the plugin version `1.5.<q>.<r>`, derived from the run ID (`q` = run ID ÷ 65535, `r` = the remainder), because Jellyfin needs four numeric version parts.

## Licence and attribution

Licensed under GPL-3.0; see [LICENSE](LICENSE).

YouTube Archivar for Jellyfin is derived from the [TubeArchivist Jellyfin plugin](https://github.com/tubearchivist/tubearchivist-jf-plugin) by DarkFighterLuke and contributors.

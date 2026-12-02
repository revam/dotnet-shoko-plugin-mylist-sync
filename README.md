# Shoko MyList Sync Plugin

A [Shoko](https://shokoanime.com/) plugin for planning an AniDB MyList sync, reviewing every step it would take, and applying only the steps you pick.

## Features

- **Scoped Plans** — Plan a sync of the whole collection, or of one group, series, episode or file.
- **Sync Options** — Choose the watched sync mode, the watched episode mode, the targets (videos, episodes or both), the fetch mode, and whether to read or set watched and unwatched states and update storage states, for this plan only. Storage state and delete type follow the server settings.
- **Review Before Applying** — See each step's kind, direction, description, file, episode, the local watched date and the MyList entry it compares against. Steps that would change something are selected for you, and the totals are counted by direction.
- **Change a Step** — Deselect steps, or change what a step does, before applying the rest.
- **Deep Link Support** — Open the page scoped to a group, series, episode or file with `?scope=Series&id=123`. Series and episodes link to the page from their resources.

Planning changes nothing, though the MyList itself is still fetched, since the plan is worked out from it. Applying sends only each step's kind and IDs; the values written are taken from the current state when it runs.

## Installation

### GUI (Recommended)

1. Open the Shoko Web UI and navigate to **Settings → Plugins → Repositories**.
2. Add the manifest URL:
   ```
   https://raw.githubusercontent.com/revam/dotnet-shoko-plugin-mylist-sync/metadata/manifest.json
   ```
3. Go to **Settings → Plugins → Browse** and find **MyList Sync**.
4. Click **Install** on the desired version.
5. Restart Shoko.

### Manual

1. Download the latest release archive from the [Releases](https://github.com/revam/dotnet-shoko-plugin-mylist-sync/releases) page.
2. Extract it into a folder of its own in your Shoko `plugins` directory.
3. Restart Shoko.

## Usage

The page is listed among the plugin's pages in the Web UI, for admins only. It signs in with the Web UI's own session; opened on its own, it asks for an admin's API key.

## API

The plugin adds no endpoints of its own besides serving the page at `/api/plugin/MylistSync/Assets/dashboard`. The page talks to Shoko's APIv3 directly, and every route needs an admin:

| Action | Route |
|---|---|
| Plan a sync of everything | `POST /api/v3/AniDB/MyList/Sync/Plan` |
| Plan a sync of one group, series, episode or file | `POST /api/v3/AniDB/MyList/Sync/Plan/{Group\|Series\|Episode\|File}/{id}` |
| Apply the selected steps | `POST /api/v3/AniDB/MyList/Sync/Plan/Apply` |

The plan routes take the sync options as their body. A route answers `409` while another MyList sync is running.

## Building from Source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
dotnet restore
dotnet build --configuration Release
```

The compiled assembly will be located at `source/bin/Release/net10.0/Shoko.Plugin.MylistSync.dll`.

## License

This project is licensed under the MIT License.

# Franchise Collections for Jellyfin

![Franchise Collections](images/logo.png)

Automatically creates and maintains movie franchise collections, e.g. *The Matrix Collection* or *Shrek Collection*,
using the franchise ("collection") data that Jellyfin's built-in TMDb metadata provider already stores on each movie.

| Jellyfin server | Package |
|---|---|
| 12.x | `franchise-collections_<version>_jellyfin-12.zip` |
| 10.11.x | `franchise-collections_<version>_jellyfin-10.11.zip` |

## How it works

- Movies are grouped by their TMDb collection ID. You can limit this to particular libraries in the settings; by default every library is used. Collections themselves are server-wide. Once you own at least *N* movies from a franchise (default 2), a collection is created, and Jellyfin then fetches its poster and overview from TMDb.
- Existing collections are reused instead of duplicated: first by TMDb ID, then by an exact name match (that also covers collections made by Jellyfin's own "Automatically add to collection" library option).
- Updates happen:
  - about 2 minutes after movies are added or their metadata changes, so a whole library scan triggers one sync, and
  - daily at 4 AM (**Dashboard → Scheduled Tasks → Library → Sync franchise collections**), and
  - whenever you click **Sync now** on the plugin's settings page.
- Movies you added to a collection by hand are never removed. With "Remove stale movies" turned on, a movie is removed only when TMDb now lists it under a *different* franchise.
- **Sync and override** on the settings page makes every franchise collection match TMDb exactly, once. It removes anything you added by hand, takes over a collection that has a franchise's name but a different or stale TMDb ID, deletes franchise collections below the minimum, and **deletes every collection that isn't a franchise**, including ones you made yourself (the movies are kept). Excluded franchises and locked collections are never touched. With libraries ticked, collections holding movies from other libraries, and those movies, are left alone.
- **Locked collections** ("Lock this item" in the metadata editor) are left exactly as they are by every sync: no movies added or removed, no new order or poster, never deleted.
- **Universes** (optional): tick the universes you want in the settings, such as the *Marvel Cinematic Universe*, *Star Wars Universe* or *Middle-earth*, to also get one big collection of their franchises and standalone movies. One is created when you own enough movies (the same minimum) from at least two of its franchises. The movies stay in their own franchise collections too. TMDb has no posters for universes, so one is made from the movie posters.
  - Add your own, one per line: `Rocky Universe = Rocky Collection; Creed Collection`. Entries are TMDb franchise names, movie titles or `tag:<name>`. Using a built-in universe's name adds to it.
  - **Sync and override** keeps ticked universes, but removes movies you added to them by hand, and deletes the collections of universes you've unticked.
- **Discord notifications** (optional): add a webhook URL in the settings and every sync that creates, fills or deletes collections posts a summary. It leads with the biggest change, showing a row of its movie posters and the collection poster. Syncs that change nothing stay quiet.

## Build

Requires the .NET 9 and .NET 10 SDKs.

```powershell
.\package.ps1
```

The zips are written to `artifacts\`.

## Install

### From the plugin repository (recommended)

1. In Jellyfin, go to **Dashboard → Plugins → Repositories** (in 10.11: **Catalog → ⚙ Settings**) and add a repository:
   - Name: `Franchise Collections`
   - URL: `https://raw.githubusercontent.com/TNT24/jellyfin-plugin-franchise-collections/main/manifest.json`
2. Install **Franchise Collections** from the catalog. Jellyfin picks the build that matches your server version.
3. Restart Jellyfin. Go to **Dashboard → Plugins → Franchise Collections** to change settings, then click **Sync now**.

### Manually

1. Stop Jellyfin.
2. Copy the ready-made folder for your server version, `artifacts\jellyfin-12\Franchise Collections_1.0.0.1`
   or `artifacts\jellyfin-10.11\Franchise Collections_1.0.0.1`, into the server's plugin directory:
   - Windows: `%ProgramData%\Jellyfin\Server\plugins`
   - Linux: `/var/lib/jellyfin/plugins`
   - Docker: `/config/plugins`
3. (Or create a `Franchise Collections_1.0.0.1` folder there yourself and extract the matching zip into it.)
4. Start Jellyfin. Go to **Dashboard → Plugins → Franchise Collections** to change settings, then click **Sync now**.

Your movie libraries must use the TMDb metadata downloader (the default). If a movie isn't being picked up, refresh its metadata
so it gets its TMDb collection ID.

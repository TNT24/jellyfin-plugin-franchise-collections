using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Plugin.FranchiseCollections.Configuration;

namespace Jellyfin.Plugin.FranchiseCollections.Services;

/// <summary>
/// The built-in universes, and the user's own from the settings.
/// </summary>
public static class UniverseCatalog
{
    private const string TagPrefix = "tag:";

    /// <summary>
    /// Gets the built-in universes, in the order the settings page lists them. The ids were checked against TMDb.
    /// Where TMDb has a keyword for the universe, it also picks up movies released later.
    /// </summary>
    public static IReadOnlyList<Universe> BuiltIn { get; } =
    [
        new(
            "mcu",
            "Marvel Cinematic Universe",
            "Marvel Studios' connected movies, from Iron Man and The Avengers onwards.",
            ["131292", "131295", "131296", "86311", "284433", "422834", "618529", "529892", "623911", "531241"],
            ["1724", "497698", "566525", "524434", "609681", "533535", "986056", "617126"],
            [],
            ["marvel cinematic universe (mcu)"]),
        new(
            "x-men",
            "X-Men Universe",
            "The X-Men movies, with Wolverine, Deadpool and The New Mutants.",
            ["748", "453993", "448150"],
            ["340102"],
            [],
            []),
        new(
            "spider-man",
            "Spider-Man Universe",
            "Every live-action Spider-Man series, the Spider-Verse movies, and spin-offs such as Venom.",
            ["556", "125574", "531241", "573436", "558216"],
            ["526896", "634492", "539972"],
            [],
            []),
        new(
            "dceu",
            "DC Extended Universe",
            "The connected DC movies that began with Man of Steel.",
            [],
            ["49521", "209112", "297761", "297762", "141052", "791373", "297802", "287947", "495764", "436969", "436270", "298618", "565770"],
            [],
            ["dc extended universe (dceu)"]),
        new(
            "dcu",
            "DC Universe",
            "DC Studios' connected movies, beginning with Superman (2025).",
            [],
            ["1061474", "1081003"],
            [],
            ["dc universe (dcu)"]),
        new(
            "star-wars",
            "Star Wars Universe",
            "The Skywalker saga, with standalone stories such as Rogue One and Solo.",
            ["10", "133830"],
            ["330459", "348350", "12180", "1228710"],
            [],
            []),
        new(
            "star-trek",
            "Star Trek Universe",
            "The Original Series, The Next Generation and Kelvin timeline movies.",
            ["151", "115570", "115575"],
            ["1114894"],
            [],
            []),
        new(
            "middle-earth",
            "Middle-earth",
            "The Lord of the Rings, The Hobbit and The War of the Rohirrim.",
            ["119", "121938"],
            ["839033"],
            [],
            []),
        new(
            "wizarding-world",
            "Wizarding World",
            "The Harry Potter and Fantastic Beasts movies.",
            ["1241", "435259"],
            [],
            [],
            []),
        new(
            "alien-predator",
            "Alien & Predator Universe",
            "The Alien and Predator movies, their prequels and their crossovers.",
            ["8091", "135416", "1434946", "399", "115762"],
            ["1242898", "1376434"],
            [],
            []),
        new(
            "conjuring",
            "The Conjuring Universe",
            "The Conjuring, with Annabelle, The Nun and The Curse of La Llorona.",
            ["313086", "402074", "968052"],
            ["480414"],
            [],
            []),
        new(
            "monsterverse",
            "MonsterVerse",
            "Legendary's connected Godzilla and Kong movies.",
            [],
            ["124905", "293167", "373571", "399566", "823464"],
            [],
            ["monsterverse"]),
        new(
            "planet-of-the-apes",
            "Planet of the Apes Universe",
            "The original movies, the 2001 remake and the reboot series.",
            ["1709", "173710"],
            ["869"],
            [],
            []),
        new(
            "rocky-creed",
            "Rocky & Creed",
            "The Rocky movies and the Creed series that follows them.",
            ["1575", "553717"],
            [],
            [],
            []),
        new(
            "transformers",
            "Transformers Universe",
            "The live-action Transformers movies, Bumblebee and Transformers One.",
            ["8650"],
            ["424783", "698687"],
            [],
            []),
        new(
            "john-wick",
            "John Wick Universe",
            "The John Wick movies and Ballerina.",
            ["404609"],
            ["541671"],
            [],
            []),
        new(
            "despicable-me",
            "Despicable Me & Minions",
            "The Despicable Me and Minions movies.",
            ["86066", "544669"],
            [],
            [],
            []),
        new(
            "shrek",
            "Shrek Universe",
            "The Shrek and Puss in Boots movies.",
            ["2150", "94602"],
            [],
            [],
            []),
        new(
            "toy-story",
            "Toy Story & Lightyear",
            "The Toy Story movies and Lightyear.",
            ["10194"],
            ["718789"],
            [],
            []),
    ];

    /// <summary>The ticked built-in universes plus the user's own.</summary>
    /// <param name="config">Plugin settings.</param>
    /// <returns>The universes to sync.</returns>
    public static List<Universe> Enabled(PluginConfiguration config)
    {
        var universes = BuiltIn.Where(u => (config.Universes ?? []).Contains(u.Key, StringComparer.OrdinalIgnoreCase)).ToList();
        foreach (var line in (config.CustomUniverses ?? string.Empty).Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var equals = line.IndexOf('=', StringComparison.Ordinal);
            if (equals < 1)
            {
                continue;
            }

            var name = line[..equals].Trim();
            var entries = line[(equals + 1)..].Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var tags = entries.Where(IsTag).Select(e => e[TagPrefix.Length..].Trim()).Where(t => t.Length > 0).ToList();
            var names = entries.Where(e => !IsTag(e)).ToList();
            if (name.Length == 0 || tags.Count + names.Count == 0)
            {
                continue;
            }

            // A name that's already listed (built-in or an earlier line) adds to that universe.
            var index = universes.FindIndex(u => string.Equals(u.Name, name, StringComparison.OrdinalIgnoreCase));
            var universe = index >= 0
                ? universes[index]
                : BuiltIn.FirstOrDefault(u => string.Equals(u.Name, name, StringComparison.OrdinalIgnoreCase))
                    ?? new Universe("custom:" + name.ToLowerInvariant(), name, string.Empty, [], [], [], []);
            universe = universe with { Names = [.. universe.Names, .. names], Tags = [.. universe.Tags, .. tags] };
            if (index >= 0)
            {
                universes[index] = universe;
            }
            else
            {
                universes.Add(universe);
            }
        }

        return universes;
    }

    private static bool IsTag(string entry) => entry.StartsWith(TagPrefix, StringComparison.OrdinalIgnoreCase);
}

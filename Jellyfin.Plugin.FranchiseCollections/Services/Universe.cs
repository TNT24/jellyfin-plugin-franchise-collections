using System;
using System.Collections.Generic;
using System.Linq;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.FranchiseCollections.Services;

/// <summary>
/// A group of related franchises and standalone movies, such as the Marvel Cinematic Universe. TMDb has no such
/// grouping, so each universe lists what belongs to it. A movie belongs when any of the lists matches.
/// </summary>
/// <param name="Key">Stored on the collection to recognize it later. Never change a built-in universe's key.</param>
/// <param name="Name">Collection name.</param>
/// <param name="Overview">Collection description; empty for the user's own universes.</param>
/// <param name="CollectionIds">TMDb collection ids whose movies all belong.</param>
/// <param name="MovieIds">TMDb ids of single movies that belong.</param>
/// <param name="Names">Franchise names ("Rocky Collection" or just "Rocky") or movie titles that belong.</param>
/// <param name="Tags">Movie tags (Jellyfin stores TMDb's keywords as tags) that mark a movie as belonging.</param>
public sealed record Universe(
    string Key,
    string Name,
    string Overview,
    IReadOnlyCollection<string> CollectionIds,
    IReadOnlyCollection<string> MovieIds,
    IReadOnlyCollection<string> Names,
    IReadOnlyCollection<string> Tags)
{
    private static readonly string TmdbCollectionKey = MetadataProvider.TmdbCollection.ToString();
    private static readonly string TmdbKey = MetadataProvider.Tmdb.ToString();

    /// <summary>Whether the movie belongs to this universe.</summary>
    /// <param name="movie">The movie.</param>
    /// <returns>True if it belongs.</returns>
    public bool Contains(Movie movie)
    {
        return (movie.GetProviderId(TmdbCollectionKey) is { Length: > 0 } collectionId && CollectionIds.Contains(collectionId))
            || (movie.GetProviderId(TmdbKey) is { Length: > 0 } movieId && MovieIds.Contains(movieId))
            || (Names.Count > 0 && Names.Any(name => IsNamed(movie, name)))
            || (Tags.Count > 0 && movie.Tags.Any(tag => Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)));
    }

    private static bool IsNamed(Movie movie, string name)
    {
        return string.Equals(movie.Name, name, StringComparison.OrdinalIgnoreCase)
            || string.Equals(movie.CollectionName, name, StringComparison.OrdinalIgnoreCase)
            || string.Equals(movie.CollectionName, name + " Collection", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Whether the movies come from more than one franchise. If not, the universe would only repeat the franchise's
    /// own collection (e.g. Middle-earth when you only own The Lord of the Rings).
    /// </summary>
    /// <param name="movies">The universe's movies.</param>
    /// <returns>True if they span at least two franchises or standalone movies.</returns>
    public static bool SpansFranchises(IEnumerable<Movie> movies)
    {
        return movies
            .Select(m => m.GetProviderId(TmdbCollectionKey) is { Length: > 0 } id ? id : m.Id.ToString())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Skip(1)
            .Any();
    }
}

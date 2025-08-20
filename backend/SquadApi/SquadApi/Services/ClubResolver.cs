namespace SquadApi.Services;

// Maps names and nicknames to canonical club names (and optionally known IDs).
public static class ClubResolver
{
    private static readonly (string Canonical, int? ApiFootballId, string[] Aliases)[] Clubs =
    [
        ("Manchester United", 33, new[] {"man utd","man united","red devils"}),
        ("West Ham United", 48, new[] {"west ham","the hammers","hammers"}),
        ("Arsenal", 42, new[] {"gunners"}),
        ("Chelsea", 49, new[] {"blues"}),
        ("Liverpool", 40, new[] {"reds"}),
        ("Manchester City", 50, new[] {"man city","citizens","sky blues"}),
        ("Tottenham Hotspur", 47, new[] {"spurs"}),
    ];

    public static (string Canonical, int? ApiFootballId)? Resolve(string query)
    {
        var q = query.Trim().ToLowerInvariant();
        foreach (var (canonical, id, aliases) in Clubs)
        {
            if (canonical.ToLowerInvariant() == q) return (canonical, id);
            if (aliases.Any(a => a == q)) return (canonical, id);
        }
        return null;
    }
}
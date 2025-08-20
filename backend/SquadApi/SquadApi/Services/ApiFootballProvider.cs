using System.Net.Http.Json;
using SquadApi.Models;

namespace SquadApi.Services;

/// <summary>
/// Live data via API-Football (https://www.api-football.com/).
/// Requires env var: API_FOOTBALL_KEY
/// Premier League league id = 39. Includes headshots.
/// </summary>
public sealed class ApiFootballProvider : ISquadProvider
{
    private readonly HttpClient _http;

    public ApiFootballProvider(HttpClient http)
    {
        _http = http;
        var key = Environment.GetEnvironmentVariable("API_FOOTBALL_KEY");
        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("API_FOOTBALL_KEY env var not set.");

        _http.DefaultRequestHeaders.Add("x-apisports-key", key);
        _http.BaseAddress = new Uri("https://v3.football.api-sports.io/");
    }

    private static async Task<int?> ResolveTeamIdAsync(HttpClient http, string nameOrAlias, CancellationToken ct)
    {
        // Try exact league bound search to stay in EPL (league 39)
        var url = $"teams?name={Uri.EscapeDataString(nameOrAlias)}&league=39";
        var res = await http.GetFromJsonAsync<dynamic>(url, ct);
        if (res is null) return null;
        try
        {
            var response = res.response;
            if (response.Count == 0) return null;
            return (int)response[0].team.id;
        }
        catch { return null; }
    }

    public async Task<SquadResponse> GetSquadAsync(string teamQuery, CancellationToken ct = default)
    {
        var resolved = ClubResolver.Resolve(teamQuery);
        int? teamId = resolved?.ApiFootballId;

        if (teamId is null)
        {
            teamId = await ResolveTeamIdAsync(_http, teamQuery, ct);
            if (teamId is null)
                throw new InvalidOperationException($"Could not resolve team '{teamQuery}' in Premier League.");
        }

        // Pull players for 2024/2025 season in EPL
        var url = $"players?team={teamId}&league=39&season=2024";
        var data = await _http.GetFromJsonAsync<dynamic>(url, ct);
        if (data is null) throw new InvalidOperationException("No data returned from API-Football.");

        // Some APIs paginate; collect all pages if present
        int totalPages = (int)(data.paging.total ?? 1);
        var allPlayers = new List<dynamic>(data.response.ToObject<List<dynamic>>());

        for (int p = 2; p <= totalPages; p++)
        {
            var pageUrl = $"{url}&page={p}";
            var page = await _http.GetFromJsonAsync<dynamic>(pageUrl, ct);
            if (page is not null) allPlayers.AddRange(page.response.ToObject<List<dynamic>>());
        }

        // Normalize
        var sample = allPlayers.FirstOrDefault();
        string teamName = sample is null ? resolved?.Canonical ?? teamQuery
                                         : (string)sample.statistics[0].team.name;

        var players = new List<PlayerDto>();
        foreach (var item in allPlayers)
        {
            var p = item.player;
            var stats = item.statistics[0];
            string first = (string?)p.firstname ?? "";
            string last = (string?)p.lastname ?? ((string?)p.name ?? "");
            DateOnly? dob = null;
            if (DateTime.TryParse((string?)p.birth?.date, out var dt)) dob = DateOnly.FromDateTime(dt);
            string pos = (string?)stats.games?.position ?? "—";
            string photo = (string?)p.photo ?? "";

            players.Add(new PlayerDto
            {
                FirstName = first,
                LastName = last,
                DateOfBirth = dob,
                Position = pos,
                PhotoUrl = photo
            });
        }

        return new SquadResponse
        {
            TeamId = teamId.Value.ToString(),
            TeamName = teamName,
            QueryUsed = teamQuery,
            Players = players.OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToList()
        };
    }
}
using SquadApi.Models;

namespace SquadApi.Services;

public class StaticMockProvider : ISquadProvider
{
    private static readonly Dictionary<string, SquadResponse> Data =
        new(StringComparer.OrdinalIgnoreCase)
    {
        ["Manchester United"] = new SquadResponse
        {
            TeamId = "33",
            TeamName = "Manchester United",
            QueryUsed = "Manchester United",
            Players =
            {
                new PlayerDto { FirstName="Marcus", LastName="Rashford", DateOfBirth=new DateOnly(1997,10,31), Position="F", PhotoUrl="https://media.api-sports.io/football/players/135.png" },
                new PlayerDto { FirstName="Bruno", LastName="Fernandes", DateOfBirth=new DateOnly(1994,9,8), Position="M", PhotoUrl="https://media.api-sports.io/football/players/1485.png" }
            }
        },
        ["West Ham United"] = new SquadResponse
        {
            TeamId = "48",
            TeamName = "West Ham United",
            QueryUsed = "West Ham United",
            Players =
            {
                new PlayerDto { FirstName="Jarrod", LastName="Bowen", DateOfBirth=new DateOnly(1996,12,20), Position="F", PhotoUrl="https://media.api-sports.io/football/players/18919.png" }
            }
        }
    };

    public Task<SquadResponse> GetSquadAsync(string teamQuery, CancellationToken ct = default)
    {
        var resolved = ClubResolver.Resolve(teamQuery);
        var key = resolved?.Canonical ?? teamQuery;
        if (!Data.ContainsKey(key))
            throw new InvalidOperationException($"No data for '{teamQuery}'. Try Manchester United / The Hammers");
        var squad = Data[key];
        squad.QueryUsed = teamQuery;
        return Task.FromResult(squad);
    }
}
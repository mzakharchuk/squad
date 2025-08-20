using SquadApi.Models;

namespace SquadApi.Services;

public interface ISquadProvider
{
    Task<SquadResponse> GetSquadAsync(string teamQuery, CancellationToken ct = default);
}
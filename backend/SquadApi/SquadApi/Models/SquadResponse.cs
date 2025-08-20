namespace SquadApi.Models;

public class SquadResponse
{
    public string TeamId { get; set; } = "";
    public string TeamName { get; set; } = "";
    public string QueryUsed { get; set; } = "";
    public List<PlayerDto> Players { get; set; } = new();
}
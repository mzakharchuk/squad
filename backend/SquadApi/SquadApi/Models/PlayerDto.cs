namespace SquadApi.Models;

public class PlayerDto
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public DateOnly? DateOfBirth { get; set; }
    public string Position { get; set; } = "";
    public string PhotoUrl { get; set; } = "";
}
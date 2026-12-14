namespace CampusFootball.Api.Models;

internal class Venue
{
    public int Id { get; init; }
    public required string Address { get; set; }
    public required string Name { get; set; }
}
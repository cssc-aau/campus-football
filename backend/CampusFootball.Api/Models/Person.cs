namespace CampusFootball.Api.Models;

public class Person
{
    public int Id { get; init; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public ICollection<TeamRole> TeamRoles { get; } = [];
}
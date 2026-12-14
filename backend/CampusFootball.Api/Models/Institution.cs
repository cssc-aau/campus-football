namespace CampusFootball.Api.Models;

internal class Institution
{
    public int Id { get; init; }
    public required string Name { get; set; }

    public int? ParentId { get; private set; }
    public Institution? Parent { get; private set; }

    // navigational property
    public ICollection<Team> Teams { get; } = [];
}
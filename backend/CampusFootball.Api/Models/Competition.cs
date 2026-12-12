namespace CampusFootball.Api.Models;

internal class Competition
{
    public int Id { get; init; }
    public required string Name { get; set; }

    //The different "instances" of the competition. Champions League: 25/26, 26/27 ...
    public ICollection<CompetitionSeason> Seasons { get; } = [];
}
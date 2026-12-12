using Microsoft.EntityFrameworkCore;

namespace CampusFootball.Api.Models;

[PrimaryKey(nameof(CompetitionId), nameof(SeasonId))]
internal class CompetitionSeason
{
    public int CompetitionId { get; init; }
    public Competition? Competition { get; init; }

    public int SeasonId { get; init; }
    public Season? Season { get; init; }

    public ICollection<Match> Matches { get; } = [];
}
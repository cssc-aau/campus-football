using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusFootball.Api.Models;

internal abstract class TeamRole
{
    public int Id { get; init; }
    public int PersonId { get; init; }
    public Person? Person { get; init; }

    public int TeamId { get; init; }
    public Team? Team { get; init; }

    public int FromSeasonId { get; init; }
    public Season? FromSeason { get; init; }

    public int? ToSeasonId { get; private set; }
    public Season? ToSeason { get; private set; }
}
internal class Player : TeamRole { }
internal class Coach : TeamRole { }
internal class Leader : TeamRole { }

internal class TeamRoleConfiguration : IEntityTypeConfiguration<TeamRole>
{
    public void Configure(EntityTypeBuilder<TeamRole> builder)
    {
        // TPH (Table-per-Hierarchy) mapping strategy for static typing - until specializations introduce attributes
        builder.UseTphMappingStrategy()
          .HasDiscriminator<string>("RoleType");
    }
}
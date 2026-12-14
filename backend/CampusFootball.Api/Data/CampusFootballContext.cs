using CampusFootball.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace CampusFootball.Api.Data;

internal sealed class CampusFootballContext : DbContext
{
    //Required public constructor st. configuration from AddDbContext is passed to the base constructor for DbContext. 
    public CampusFootballContext(DbContextOptions<CampusFootballContext> options)
      : base(options) { }

    //Seasons & Competitions
    internal DbSet<Season> Seasons => Set<Season>();
    internal DbSet<Competition> Competitions => Set<Competition>();
    internal DbSet<CompetitionSeason> CompetitionSeasons => Set<CompetitionSeason>();

    //Matches
    internal DbSet<Match> Matches => Set<Match>();
    internal DbSet<MatchEvent> MatchEvents => Set<MatchEvent>();
    internal DbSet<Goal> Goals => Set<Goal>();
    internal DbSet<Card> Cards => Set<Card>();

    internal DbSet<Venue> Venues => Set<Venue>();

    //Teams & Roles
    internal DbSet<Team> Teams => Set<Team>();
    internal DbSet<TeamRole> TeamRoles => Set<TeamRole>();
    internal DbSet<Player> Players => Set<Player>();
    internal DbSet<Coach> Coaches => Set<Coach>();
    internal DbSet<Leader> Leaders => Set<Leader>();

    internal DbSet<Institution> Institutions => Set<Institution>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Discovers & applies all explicit database-model mapping configurations, which implement IEntityTypeConfiguration<Model>.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CampusFootballContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        //Singular table names from model class, instead of plural from DbSet variables 
        configurationBuilder.Conventions.Remove(typeof(TableNameFromDbSetConvention));
    }
}
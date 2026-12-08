using Microsoft.EntityFrameworkCore;

using TBSCore.Domain.AI;
using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Campaigns;
using TBSCore.Domain.Entities.Cities;
using TBSCore.Domain.Entities.Diplomacy;
using TBSCore.Domain.Entities.Factions;
using TBSCore.Domain.Entities.Users;

namespace TBSCore.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<City> Cities { get; set; }
    public DbSet<Faction> Factions { get; set; }
    public DbSet<DiplomacyRelation> DiplomacyRelations { get; set; }
    public DbSet<DiplomacyOffer> DiplomacyOffers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Army> Armies { get; set; }
    public DbSet<AiFactionAgent> AiFactionAgents { get; set; }
    public DbSet<Campaign> Campaigns { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<string>().HaveMaxLength(256);
        builder.Properties<Enum>().HaveConversion<string>();
    }
}
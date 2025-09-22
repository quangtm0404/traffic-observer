using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

public class TrafficDbContext : DbContext
{
    public DbSet<Road> Roads => Set<Road>();
    public DbSet<TrafficSegment> TrafficSegments => Set<TrafficSegment>();
    public DbSet<TrafficObservation> TrafficObservations => Set<TrafficObservation>();

    public TrafficDbContext(DbContextOptions<TrafficDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("postgis");

        modelBuilder.Entity<Road>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Geom).HasColumnType("geometry(MultiLineString, 4326)");
        });

        modelBuilder.Entity<TrafficSegment>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Geom).HasColumnType("geometry(LineString, 4326)");
        });

        modelBuilder.Entity<TrafficObservation>(e =>
        {
            e.HasKey(o => o.Id);
        });
    }
}

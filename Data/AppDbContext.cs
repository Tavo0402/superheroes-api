using Microsoft.EntityFrameworkCore;
using SuperHeroAPI.Entities;

namespace SuperHeroAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Superhero> SuperHeroes { get; set; }
        public DbSet<Powerstats> Powerstats { get; set; }
        public DbSet<Biography> Biographies { get; set; }
        public DbSet<Appearance> Appearances { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<Connections> Connections { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Superhero>().ToTable("Superheroes").HasIndex(s => s.Name).IsUnique();
            modelBuilder.Entity<Powerstats>().ToTable("Powerstats");
            modelBuilder.Entity<Biography>().ToTable("Biographies");
            modelBuilder.Entity<Appearance>().ToTable("Appearances");
            modelBuilder.Entity<Work>().ToTable("Works");
            modelBuilder.Entity<Connections>().ToTable("Connections");

            base.OnModelCreating(modelBuilder);
        }
    }
}

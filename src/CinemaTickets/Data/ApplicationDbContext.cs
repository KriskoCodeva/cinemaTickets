using cinemaTickets.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Actor> Actors => Set<Actor>();
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<ActorMovie> ActorsMovies => Set<ActorMovie>();
        public DbSet<Cinema> Cinemas => Set<Cinema>();
        public DbSet<Producer> Producers => Set<Producer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>().Property(m => m.Price).HasPrecision(10, 2);

            // The table keeps its old name, so the existing migration stays valid.
            modelBuilder.Entity<ActorMovie>().ToTable("Actors_Movies");
            modelBuilder.Entity<ActorMovie>().HasKey(am => new { am.ActorId, am.MovieId });
            modelBuilder.Entity<ActorMovie>().HasOne(am => am.Movie).WithMany(m => m.ActorsMovies).HasForeignKey(am => am.MovieId);
            modelBuilder.Entity<ActorMovie>().HasOne(am => am.Actor).WithMany(a => a.ActorsMovies).HasForeignKey(am => am.ActorId);
        }
    }
}

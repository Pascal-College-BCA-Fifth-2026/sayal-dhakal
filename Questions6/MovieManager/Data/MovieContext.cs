using Microsoft.EntityFrameworkCore;
using MovieManager.Models;

namespace MovieManager.Data
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<Actor> Actors { get; set; }

        public DbSet<Character> Characters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Character>()
                .HasKey(c => new { c.MovieId, c.ActorId });

            modelBuilder.Entity<Character>()
                .HasOne(c => c.Movie)
                .WithMany(m => m.Characters)
                .HasForeignKey(c => c.MovieId);

            modelBuilder.Entity<Character>()
                .HasOne(c => c.Actor)
                .WithMany(a => a.Characters)
                .HasForeignKey(c => c.ActorId);
        }
    }
}
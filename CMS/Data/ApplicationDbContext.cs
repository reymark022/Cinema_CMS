using Microsoft.EntityFrameworkCore;
using CMS.Models;

namespace CMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Cinema & Hall Tables
        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<BlockedSeat> BlockedSeats { get; set; }

        // Movie & Review Tables
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<MovieSchedule> MovieSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Cinema-Hall relationship
            modelBuilder.Entity<Hall>()
                .HasOne(h => h.Cinema)
                .WithMany(c => c.Halls)
                .HasForeignKey(h => h.CinemaId);

            // Configure Movie-Review relationship
            modelBuilder.Entity<Review>()
                .HasOne<Movie>()
                .WithMany(m => m.Reviews)
                .HasForeignKey(r => r.MovieId);
        }
    }
}
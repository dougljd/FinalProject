using Microsoft.EntityFrameworkCore;
using FinalProject.Models;

namespace FinalProject.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<FinalProject.Models.Movies> Movies { get; set; } = default!;
        public DbSet<FinalProject.Models.Members> Members { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Movies>().HasData(
                new Movies { MovieId = 1, Title = "Inception", Director = "Christopher Nolan", ReleaseDate = new DateTime(2010, 7, 16), Genre = "Science Fiction" },
                new Movies { MovieId = 2, Title = "The Dark Knight", Director = "Christopher Nolan", ReleaseDate = new DateTime(2008, 7, 18), Genre = "Action" },
                new Movies { MovieId = 3, Title = "Interstellar", Director = "Christopher Nolan", ReleaseDate = new DateTime(2014, 11, 7), Genre = "Science Fiction" }
            );
        }
    }
}
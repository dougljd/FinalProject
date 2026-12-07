using Microsoft.EntityFrameworkCore;
using FinalProject.Models;

namespace FinalProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Members> Members { get; set; }
        public DbSet<Movies> Movies { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<Hobby> Hobby { get; set; }
    }
}
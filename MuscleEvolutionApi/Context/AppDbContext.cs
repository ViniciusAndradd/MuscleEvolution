using Microsoft.EntityFrameworkCore;
using MuscleEvolutionApi.Entities;

namespace MuscleEvolutionApi.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}

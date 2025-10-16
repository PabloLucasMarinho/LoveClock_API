using LoveClock.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoveClock.Infrastructure.DataAccess
{
    public class LoveClockDbContext : DbContext
    {
        public LoveClockDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Dedication> Dedication { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoveClockDbContext).Assembly);
        }
    }
}

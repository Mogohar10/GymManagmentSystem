using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagmentSystem.Contexts
{
    public class GymDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; DataBase = GymDb; Trusted_Connection = True; TrustServerCertificate = True");
        }

        public DbSet<Member> Member { get; set; }
        public DbSet<Trainer> Trainer { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Plan> Plan { get; set; }
        public DbSet<MemberShip> MemberShip { get; set; }

    }
}

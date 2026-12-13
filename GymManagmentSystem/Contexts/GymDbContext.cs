using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagmentSystem.Contexts
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        public DbSet<Member> Member { get; set; }
        public DbSet<Trainer> Trainer { get; set; }
        public DbSet<Session> Session { get; set; }
        public DbSet<Plan> Plan { get; set; }
        public DbSet<MemberShip> MemberShip { get; set; }

    }
}

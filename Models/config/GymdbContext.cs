using gym.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace gym.Models.config
{
    public class GymdbContext:DbContext
    {
      public GymdbContext(DbContextOptions<GymdbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Plan> plans { get; set; }
        public DbSet<Member> members { get; set; }
        public DbSet<MemberPlan> memberPlans { get; set; }
        public DbSet<Session> sessions { get; set; }
        public DbSet<trainer> trainers { get; set; }



    }
}

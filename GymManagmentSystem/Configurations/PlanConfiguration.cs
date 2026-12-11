using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.Price)
                            .HasPrecision(18, 2);
            builder.ToTable(x =>
            {

                x.HasCheckConstraint("ck_DurationDaysConstraints", "DurationDay between 1 AND 365");
            });

        }
    }
}

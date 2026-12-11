using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("ck_capacityConstraint", "capacity between 1 And 25");
                x.HasCheckConstraint("ck_StartEndDateConstraint", "EndDate > StartDate");
            });

            builder.HasOne(S => S.Trainer)
                .WithMany(T => T.Sessions)
                .HasForeignKey(F => F.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

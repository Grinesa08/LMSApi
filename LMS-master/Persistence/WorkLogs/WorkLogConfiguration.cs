using EcommerceDomain.WorkLogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace EcommercePersistence.WorkLogs
{
    public class WorkLogConfiguration : IEntityTypeConfiguration<WorkLog>
    {
        public void Configure(EntityTypeBuilder<WorkLog> builder)
        {
            builder.HasKey(w => w.Id);

            builder.HasOne(w => w.Employee)
                   .WithMany(e => e.WorkLogs)
                   .HasForeignKey(e => e.EmployeeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
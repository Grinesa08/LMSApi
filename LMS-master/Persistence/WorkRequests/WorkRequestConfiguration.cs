using EcommerceDomain.WorkLogs;
using EcommerceDomain.WorkRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcommercePersistence.WorkRequests
{
    public class WorkRequestConfiguration : IEntityTypeConfiguration<WorkRequest>
    {
        public void Configure(EntityTypeBuilder<WorkRequest> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.RequestingEmployee)
                .WithMany(e => e.WorkRequests)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Lead)
                .WithMany(e => e.WorkRequestsToProccess)
                .HasForeignKey(x => x.LeadId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

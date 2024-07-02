using EcommerceDomain.LeaveRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcommercePersistence.LeaveRequests
{
    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.HasKey(lr => lr.Id);

            builder.HasOne(lr => lr.RequestingEmployee)
                   .WithMany(e => e.LeaveRequests)
                   .HasForeignKey(lr => lr.RequestingEmployeeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(lr => lr.ApprovedBy)
                   .WithMany(e => e.ApprovedLeaveRequests)
                   .HasForeignKey(lr => lr.ApprovedById)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(lr => lr.LeaveType)
                   .WithMany(lt => lt.LeaveRequests)
                   .HasForeignKey(lr => lr.LeaveTypeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
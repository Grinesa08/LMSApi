using EcommerceDomain.LeaveAllovations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcommercePersistence.LeaveAllocations
{
    public class LeaveAllocationConfiguration : IEntityTypeConfiguration<LeaveAllocation>
    {
        public void Configure(EntityTypeBuilder<LeaveAllocation> builder)
        {
            builder.HasKey(la => la.Id);

            builder.HasOne(la => la.Employee)
                   .WithMany(e => e.LeaveAllocations)
                   .HasForeignKey(la => la.EmployeeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(la => la.LeaveType)
                   .WithMany(lt => lt.LeaveAllocations)
                   .HasForeignKey(la => la.LeaveTypeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
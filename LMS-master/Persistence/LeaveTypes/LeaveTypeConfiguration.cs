using EcommerceDomain.LeaveTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace EcommercePersistence.LeaveTypes
{
    public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
    {
        public void Configure(EntityTypeBuilder<LeaveType> builder)
        {
            builder.HasData(
                 new LeaveType { Id = 1, Name = "Sick", DefaultDays = 20, DateCreated = DateTime.Now},
                 new LeaveType { Id = 2, Name = "Unpaid", DefaultDays = 10, DateCreated = DateTime.Now },
                 new LeaveType { Id = 3, Name = "Replacement", DateCreated = DateTime.Now },
                 new LeaveType { Id = 4, Name = "Annual", DateCreated = DateTime.Now }
            );
        }
    }
}

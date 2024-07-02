using LMS.Domain.Employees;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Persistence.Employees
{
    public class EmployeeConfiguration
           : IEntityTypeConfiguration<Employee>
    {

        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(p => p.Id);

            builder.HasOne(e => e.Manager)
                   .WithMany(e => e.Employees)
                   .HasForeignKey(e => e.ReportsToId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
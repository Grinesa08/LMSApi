using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using LMS.Application.Interfaces;
using LMS.Domain.Employees;
using LMS.Persistence.Employees;
using EcommercePersistence.LeaveTypes;
using EcommerceDomain.LeaveTypes;
using EcommercePersistence.LeaveAllocations;
using EcommerceDomain.LeaveAllovations;
using EcommercePersistence.Holidays;
using EcommerceDomain.Holidays;
using EcommercePersistence.WorkRequests;
using EcommerceDomain.WorkRequests;
using EcommercePersistence.WorkLogs;
using EcommerceDomain.WorkLogs;


namespace EcommercePersistence
{
    public class DatabaseService : DbContext, IDatabaseService
    {
        private readonly IConfiguration _configuration;

        public DatabaseService(IConfiguration configuration)
        {
            _configuration = configuration;

           // Database.Migrate();

           //Database.EnsureCreated();
        }

        public DbSet<Employee> Employees { get; set; }

        public void Save()
        {
            this.SaveChanges();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(connectionString, b => b.MigrationsAssembly("EcommerceService")); 
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            new EmployeeConfiguration().Configure(builder.Entity<Employee>());
            new LeaveTypeConfiguration().Configure(builder.Entity<LeaveType>());
            new LeaveAllocationConfiguration().Configure(builder.Entity<LeaveAllocation>());
            new HolidayConfiguration().Configure(builder.Entity<Holiday>());
            new WorkRequestConfiguration().Configure(builder.Entity<WorkRequest>());
            new WorkLogConfiguration().Configure(builder.Entity<WorkLog>());
        }
    }
}
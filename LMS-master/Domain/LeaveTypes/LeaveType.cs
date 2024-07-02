using EcommerceDomain.LeaveAllovations;
using EcommerceDomain.LeaveRequests;
using System.ComponentModel.DataAnnotations;

namespace EcommerceDomain.LeaveTypes
{
    public class LeaveType
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int DefaultDays { get; set; }
        public DateTime DateCreated { get; set; }

        public ICollection<LeaveAllocation> LeaveAllocations { get; set; }
        public ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}

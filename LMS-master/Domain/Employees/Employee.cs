using EcommerceDomain.LeaveAllovations;
using EcommerceDomain.LeaveRequests;
using EcommerceDomain.WorkLogs;
using EcommerceDomain.WorkRequests;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS.Domain.Employees
{
    public class Employee
    {
        public string Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Position { get; set; }
        public string ReportsToId { get; set; } // the id of user which this user reports to
        public Employee Manager { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime DateJoined { get; set; }

        public ICollection<Employee> Employees { get; set;} 
        public ICollection<LeaveAllocation> LeaveAllocations { get; set; }


        [InverseProperty("RequestingEmployee")]
        public ICollection<LeaveRequest> LeaveRequests { get; set; }
        
        
        [InverseProperty("ApprovedBy")]
        public ICollection<LeaveRequest> ApprovedLeaveRequests { get; set; }

        public ICollection<WorkLog> WorkLogs { get; set; }

        public ICollection<WorkRequest> WorkRequests { get; set; }

        public ICollection<WorkRequest> WorkRequestsToProccess { get; set; }
    }
}

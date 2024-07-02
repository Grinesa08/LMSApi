using EcommerceDomain.Enums;
using LMS.Domain.Employees;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceDomain.WorkRequests
{
    public class WorkRequest
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("EmployeeId")]
        public string EmployeeId { get; set; }
        public Employee RequestingEmployee { get; set; }
        public DateTime RequestDate { get; set; }
        public bool IsApproved { get; set; } = false;
        public bool IsCancelled { get; set; } = false;

        [ForeignKey("LeadId")]
        public string LeadId { get; set; }
        public Employee Lead { get; set; }
        public WorkRequestType RequestType { get; set; }
    }
}
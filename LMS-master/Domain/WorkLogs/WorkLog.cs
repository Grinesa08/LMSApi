using LMS.Domain.Employees;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDomain.WorkLogs
{
    public class WorkLog
    {
        public int Id { get; set; }

        [ForeignKey("EmployeeId")]
        public string EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public DateTime WorkDate { get; set; }
        public int HoursWorked { get; set; }
        public bool IsProcessed { get; set; }
    }
}

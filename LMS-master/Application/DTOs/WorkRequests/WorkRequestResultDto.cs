using EcommerceDomain.Enums;

namespace EcommerceApplication.DTOs.WorkRequests
{
    public class WorkRequestResultDto
    {
        public int Id {  get; set; }
        public string LeadId {  get; set; }
        public string EmployeeId {  get; set; }
        public DateTime RequestDate {  get; set; }
        public string RequestType {  get; set; }
        public bool IsApproved {  get; set; }
        public bool IsCancelled {  get; set; }
    }
}

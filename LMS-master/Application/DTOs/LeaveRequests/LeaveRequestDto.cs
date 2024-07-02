namespace EcommerceApplication.DTOs.LeaveRequests
{
    public class LeaveRequestDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime DateRequested { get; set; }
        public string RequestsComments { get; set; }
        public DateTime DateActioned { get; set; }
        public bool Approved { get; set; }
        public bool Cancelled { get; set; }
        public string ReasonForCancelation { get; set; }
        public string ReportedToId { get; set; }
        public string RequestedById { get; set; }

    }
}

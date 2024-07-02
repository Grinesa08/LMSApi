using EcommerceDomain.Enums;

namespace EcommerceApplication.DTOs.WorkRequests
{
    public class WorkRequestDto
    {
        public DateTime RequestDate {  get; set; }
        public string RequestType { get; set; }
    }
}
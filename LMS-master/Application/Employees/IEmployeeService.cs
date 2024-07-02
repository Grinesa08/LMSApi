using EcommerceApplication.DTOs.Employees;
using EcommerceApplication.DTOs.LeaveAllocations;
using EcommerceApplication.DTOs.LeaveRequests;
using EcommerceApplication.DTOs.WorkRequests;
using EcommerceApplication.Helpers;

namespace EcommerceApplication.Employees
{
    public interface IEmployeeService
    {
        Task<OperationResult> AssignEmployeeToManager(string employeeId, string teamLeaderId);
        Task<IEnumerable<EmployeeDto>> GetAllTeamLeads();
        Task<IEnumerable<EmployeeDto>> GetAllEmployees();
        Task<IEnumerable<EmployeeDto>> GetAllUnassignedEmployees();
        Task<OperationResult> SubmitWorkHours(string employeeId, int workHours);
        Task<OperationResult> MakeWorkRequest(string employeeId, WorkRequestDto workRequest);
        Task<IEnumerable<WorkRequestResultDto>> GetWorkRequestsForTeamLeadAsync(string teamLeadId);
        Task<IEnumerable<WorkRequestResultDto>> GetWorkRequestsForEmployee(string employeeId);
        Task<OperationResult> CancelWorkRequest(string leadId, int requestId);
        Task<OperationResult> ApproveWorkRequest(string teamLeadId, int requestId);
        Task<OperationResult> MakeLeaveRequest(string employeeId, LeaveRequestCreateDto leaveRequest);
        Task<OperationResult> DeleteLeaveRequest(string employeeId, int requestId);
        Task<OperationResult> ApproveLeaveRequest(int id, string teamLeadId);
        Task<OperationResult> CancelRequest(int id, string teamLeadId, string reasonForCancelation);
        Task<OperationResult> GetLeaveTypes();
        Task<LeaveAllocationDto> GetEmployeeLeaveAllocation(string employeeId, int leaveTypeId);
        Task<OperationResult> GetEmployeeLeaveRequests(string employeeId);
        Task<OperationResult> GetRequestsReportedToTeamLead(string teamLeadId);
    }
}

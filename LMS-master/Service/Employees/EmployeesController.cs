using EcommerceApplication.DTOs.LeaveRequests;
using EcommerceApplication.DTOs.WorkRequests;
using EcommerceApplication.Employees;
using EcommerceDomain.WorkRequests;
using LMS.Domain.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static System.Net.WebRequestMethods;

namespace LMS.Service.Employees
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {

        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // 
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeService.GetAllEmployees();
            return Ok(employees);
        }

        [Authorize(Roles ="HR")]
        [HttpGet("with-no-team-lead")]
        public async Task<IActionResult> GetUnassignedEmployees()
        {
            var unassignedEmployees = await _employeeService.GetAllUnassignedEmployees();
            return Ok(unassignedEmployees);
        }

        [Authorize]
        [HttpGet("Team-Leads")]
        public async Task<IActionResult> GetAllTeamLeads()
        {
            var teamLeaders = await _employeeService.GetAllTeamLeads();
            return Ok(teamLeaders);
        }


        [Authorize(Roles = "HR")]
        [HttpPut("Assign-Employee-To-Team-Lead")]
        public async Task<IActionResult> AssignEmployeeToManager(string employeeId, string teamLeaderId)
        {
            var assignedEmployee = await _employeeService.AssignEmployeeToManager(employeeId, teamLeaderId);

            if (!assignedEmployee.Success) return BadRequest(assignedEmployee.Message);

            return Ok(assignedEmployee.Message);
        }

        // request to work overtime, or in holiday/weekend to earn replacement days
        [Authorize(Roles = "Employee")]
        [HttpPost("work-requests")]
        public async Task<IActionResult> MakeWorkRequest([FromBody] WorkRequestDto workRequest)
        {
            var employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (employeeId == null) return Unauthorized();

            var result = await _employeeService.MakeWorkRequest(employeeId, workRequest);

            if (!result.Success) return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [Authorize(Roles = "TeamLead")]
        [HttpGet("work-requests-to-team-lead")]
        public async Task<IActionResult> GetWorkRequests()
        {
            var teamLeadId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (teamLeadId == null) return Unauthorized();

            var result = await _employeeService.GetWorkRequestsForTeamLeadAsync(teamLeadId);

            return Ok(result);

        }


        [Authorize(Roles = "TeamLead")]
        [HttpPut("approve/{id}")]
        public async Task<IActionResult> ApproveWorkRequest(int id)
        {
            var teamLeadId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (teamLeadId == null) return Unauthorized();

            var result = await _employeeService.ApproveWorkRequest(teamLeadId, id);

            if(!result.Success) return BadRequest(result.Message);

            return Ok(result.Message);

        }

        [Authorize(Roles = "TeamLead")]
        [HttpPut("cancel/{id}")]
        public async Task<IActionResult> CancelWorkRequest(int id)
        {
            var teamLeadId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (teamLeadId == null) return Unauthorized();

            var result = await _employeeService.CancelWorkRequest(teamLeadId, id);

            if (!result.Success) return BadRequest(result.Message);

            return Ok(result.Message);
        }



        [Authorize(Roles = "Employee")]
        [HttpGet("work-requests")]
        public async Task<IActionResult> GetWorkRequestsForEmployee()
        {
            var employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (employeeId == null) return Unauthorized();

            var result = await _employeeService.GetWorkRequestsForEmployee(employeeId);

            return Ok(result);

        }


        [Authorize(Roles = "Employee")]
        [HttpPost("hours-worked")]
        public async Task<IActionResult> SubmitWorkHours(int workHours = 8)
        {
            var employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (employeeId == null) return Unauthorized();

            var result = await _employeeService.SubmitWorkHours(employeeId, workHours);

            if(!result.Success) return BadRequest(result.Message);

            return Ok(result.Message);   
        }

        [Authorize]
        [HttpGet("leave-types")]
        public async Task<IActionResult> GetLeaveTypes()
        {
            var leaveTypes = await _employeeService.GetLeaveTypes();

            return Ok(leaveTypes.Data);
        }


        // get your personal leave allocation based on leave type id
        [Authorize(Roles = "Employee")]
        [HttpGet("leave-allocations/leave-types/{id}")]
        public async Task<IActionResult> GetEmployeeLeaveAllocation(int id)
        {
            var employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            var leaveAllocation = await _employeeService.GetEmployeeLeaveAllocation(employeeId, id);

            return Ok(leaveAllocation);
        }


        [Authorize(Roles = "Employee")]
        [HttpGet("leave-requests")]
        public async Task<IActionResult> GetEmployeesLeaveRequests()
        {
            var employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (employeeId == null) return Unauthorized();

            var result = await _employeeService.GetEmployeeLeaveRequests(employeeId);

            if (!result.Success) return BadRequest(result.Message);

            return Ok(result.Data);
        }


        [Authorize(Roles = "Employee")]
        [HttpPost("Make-a-leave-request")]
        public async Task<IActionResult> MakeLeaveRequest(LeaveRequestCreateDto leaveRequest)
        {
            var employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (employeeId == null) return Unauthorized();

            var requestMade = await _employeeService.MakeLeaveRequest(employeeId, leaveRequest);

            if (!requestMade.Success) return BadRequest(requestMade.Message);

            return Ok(requestMade.Message);
        }

        [Authorize(Roles = "Employee")]
        [HttpDelete("delete-request/{id}")]
        public async Task<IActionResult> DeleteLeaveRequest(int id)
        {
            var employeeId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (employeeId == null) return Unauthorized();

            var processDeletion = await _employeeService.DeleteLeaveRequest(employeeId, id);

            if (!processDeletion.Success) return BadRequest(processDeletion.Message);

            return Ok(processDeletion.Message);
        }


        [Authorize(Roles = "TeamLead")]
        [HttpGet("requests-reported-to-team-lead")]
        public async Task<IActionResult> GetRequestsReportedToTeamLead()
        {
            var teamLeadId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            
            if (teamLeadId == null) return Unauthorized();

            var result = await _employeeService.GetRequestsReportedToTeamLead(teamLeadId);

            if (!result.Success) return BadRequest(result.Message);

            return Ok(result.Data);
        }


        [Authorize(Roles = "TeamLead")]
        [HttpPut("approve-leave-request/{id}")]
        public async Task<IActionResult> ApproveLeaveRequest(int id)
        {
            var teamLeadId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (teamLeadId == null) return Unauthorized();

            var processApprovement = await _employeeService.ApproveLeaveRequest(id, teamLeadId);

            if(!processApprovement.Success) return BadRequest(processApprovement.Message);

            return Ok(processApprovement.Message);
        }


        [Authorize(Roles = "TeamLead")]
        [HttpPut("cancel-leave-request/{id}")]
        public async Task<IActionResult> CancelLeaveRequest(int id, string reasonForCancelation)
        {
            var teamLeadId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            
            if (teamLeadId == null) return Unauthorized();

            var processCancelation = await _employeeService.CancelRequest(id, teamLeadId, reasonForCancelation);

            if (!processCancelation.Success) return BadRequest(processCancelation.Message);

            return Ok(processCancelation.Message);
        }

    }
}
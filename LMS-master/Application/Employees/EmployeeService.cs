using EcommerceDomain.Holidays;
using EcommerceDomain.LeaveAllovations;
using EcommerceDomain.LeaveRequests;
using EcommerceDomain.LeaveTypes;
using LMS.Application.Interfaces;
using LMS.Domain.Employees;
using Microsoft.EntityFrameworkCore;
using EcommerceApplication.Helpers;
using EcommerceApplication.DTOs.Employees;
using EcommerceApplication.DTOs.LeaveRequests;
using EcommerceApplication.DTOs.LeaveTypes;
using EcommerceApplication.DTOs.LeaveAllocations;
using EcommerceDomain.WorkLogs;
using EcommerceApplication.Interfaces;
using EcommerceApplication.DTOs.WorkRequests;
using EcommerceDomain.WorkRequests;
using EcommerceDomain.Enums;

namespace EcommerceApplication.Employees
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public EmployeeService(IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }


        public async Task<IEnumerable<EmployeeDto>> GetAllTeamLeads()
        {
            var teamLeaders = await _unitOfWork.Repository<Employee>().GetByCondition(e => e.Position == "TeamLead").ToListAsync();

            var result = teamLeaders.Select(tl => new EmployeeDto
            {
                Id = tl.Id,
                Firstname = tl.Firstname,
                Lastname = tl.Lastname,
                Position = tl.Position,
                DateJoined = tl.DateJoined
            }).ToList();

            return result;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployees()
        {
            var employees = await _unitOfWork.Repository<Employee>().GetByCondition(e => e.Position == "Employee").ToListAsync();

            var result = employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Firstname = e.Firstname,
                Lastname = e.Lastname,
                Position = e.Position,
                DateJoined = e.DateJoined
            }).ToList();

            return result;
        }


        public async Task<IEnumerable<EmployeeDto>> GetAllUnassignedEmployees()
        {
            var unAssignedEmployees = await _unitOfWork.Repository<Employee>().GetByCondition(e => e.Position == "Employee" && e.ReportsToId == null).ToListAsync();

            var result = unAssignedEmployees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Firstname = e.Firstname,
                Lastname = e.Lastname,
                Position = e.Position,
                DateJoined = e.DateJoined
            });

            return result;
        }


        public async Task<OperationResult> AssignEmployeeToManager(string employeeId, string teamLeaderId)
        {
            var existingLeader = await _unitOfWork.Repository<Employee>().GetById(tl => tl.Id == teamLeaderId && tl.Position == "TeamLead").FirstOrDefaultAsync();

            var existingEmployee = await _unitOfWork.Repository<Employee>().GetByCondition(e => e.Id == employeeId && e.ReportsToId == null && e.Position == "Employee").FirstOrDefaultAsync();

            if (existingLeader == null || existingEmployee == null) return new OperationResult { Success = false, Message = "Please recheck the IDs you have entered. No such employee or team lead found."};

            existingEmployee.ReportsToId = teamLeaderId;
            _unitOfWork.Repository<Employee>().Update(existingEmployee);


            var leaveTypes = await _unitOfWork.Repository<LeaveType>().GetAll().ToListAsync();

            foreach (var leaveType in leaveTypes)
            {
                //var defaultDays = leaveType.Name == "Sick" ? 20 : leaveType.Name == "Unpaid" ? 10 : 0;

                var leaveAllocation = new LeaveAllocation
                {
                    NumberOfDays = leaveType.DefaultDays,
                    DateCreated = DateTime.UtcNow,
                    EmployeeId = employeeId,
                    LeaveTypeId = leaveType.Id,
                    Period = DateTime.UtcNow.Year
                };

                _unitOfWork.Repository<LeaveAllocation>().Create(leaveAllocation);
            }

            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = $"HR assigned Employee with Id: {employeeId} to Team Lead with Id: {teamLeaderId}." };
        }

        
        public async Task<OperationResult> GetLeaveTypes()
        {
            var leaveTypes = await _unitOfWork.Repository<LeaveType>().GetAll().ToListAsync();

            if (leaveTypes == null) return new OperationResult { Success = false, Message = "No leave types found."};

            var leaveTypeDtos = leaveTypes.Select(lt => new LeaveTypeDto
            {
                Id = lt.Id,
                Name = lt.Name,
                DefaultDays = lt.DefaultDays
            }).ToList();

            return new OperationResult { Success = true, Data = leaveTypeDtos};
        }


        public async Task<OperationResult> MakeWorkRequest(string employeeId, WorkRequestDto workRequest)
        {
            // per testim useri munet me bo request edhe per sot
            if (workRequest.RequestDate.Date < DateTime.UtcNow.Date || workRequest.RequestDate.Year != DateTime.UtcNow.Year) return new OperationResult { Success = false, Message = "Invalid date."};

            var existingEmployee = await _unitOfWork.Repository<Employee>().GetById(e => e.Id == employeeId).FirstOrDefaultAsync();

            if (existingEmployee == null) return new OperationResult { Success = false, Message = "No such user" };

            var holidays = await _unitOfWork.Repository<Holiday>().GetAll().ToListAsync();

            
            if (workRequest.RequestType == WorkRequestType.Weekend.ToString() && workRequest.RequestDate.DayOfWeek != DayOfWeek.Saturday && workRequest.RequestDate.DayOfWeek != DayOfWeek.Sunday) 
            {
                return new OperationResult { Success = false, Message = "If your work request type is Weekend, please make sure you've chosen a date on weekend too." };
            }

            if (workRequest.RequestType == WorkRequestType.Holiday.ToString() && !holidays.Any())
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "You can not make a request for holiday. There are no holidays."
                };
            }

            if (workRequest.RequestType == WorkRequestType.Holiday.ToString() && !holidays.Any(h => h.Date.Date == workRequest.RequestDate.Date)) 
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "Your work request is Holiday. Make sure you've chosen a date that is also a holiday."
                };
            }

            if (!Enum.TryParse(workRequest.RequestType, true, out WorkRequestType requestTypeEnum))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "Invalid RequestType. Please choose one of: Overtime, Holiday, Weekend."
                };
            }


            var workRequestToAdd = new WorkRequest
            {
                EmployeeId = employeeId,
                LeadId = existingEmployee.ReportsToId,
                RequestDate = workRequest.RequestDate,
                RequestType = requestTypeEnum,
                IsApproved = false,
                IsCancelled = false
            };
           
            
            _unitOfWork.Repository<WorkRequest>().Create(workRequestToAdd);
            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = "Request submitted!"};
        }


        public async Task<IEnumerable<WorkRequestResultDto>> GetWorkRequestsForTeamLeadAsync(string teamLeadId)
        {
            var workRequests = await _unitOfWork.Repository<WorkRequest>()
                .GetByCondition(wr => wr.LeadId == teamLeadId)
                .ToListAsync();
            
            if (workRequests.Count == 0 || workRequests == null) { return null; }

            return workRequests.Select(wr => new WorkRequestResultDto
            {
                Id = wr.Id,
                EmployeeId = wr.EmployeeId,
                LeadId = wr.LeadId,
                RequestDate = wr.RequestDate,
                RequestType = wr.RequestType.ToString(),
                IsApproved = wr.IsApproved,
                IsCancelled = wr.IsCancelled
            });
        }


        public async Task<IEnumerable<WorkRequestResultDto>> GetWorkRequestsForEmployee(string employeeId)
        {
            var workRequests = await _unitOfWork.Repository<WorkRequest>()
                .GetByCondition(wr => wr.EmployeeId == employeeId)
                .ToListAsync();

            if (workRequests.Count == 0 || workRequests == null) { return null; }

            return workRequests.Select(wr => new WorkRequestResultDto
            {
                Id = wr.Id,
                EmployeeId = wr.EmployeeId,
                LeadId = wr.LeadId,
                RequestDate = wr.RequestDate,
                RequestType = wr.RequestType.ToString(),
                IsApproved = wr.IsApproved,
                IsCancelled = wr.IsCancelled
            });
        }


        public async Task<OperationResult> ApproveWorkRequest(string leadId, int requestId)
        {
            var request = await _unitOfWork.Repository<WorkRequest>().GetById(r => r.Id == requestId && !r.IsApproved && !r.IsCancelled && r.LeadId == leadId).FirstOrDefaultAsync();
            
            if (request == null)
            {
                return new OperationResult { Success = false, Message = "Request not found." };
            }

            request.IsApproved = true;
            _unitOfWork.Repository<WorkRequest>().Update(request);
            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = "Request approved successfully." };
        }


        public async Task<OperationResult> CancelWorkRequest(string leadId, int requestId)
        {
            var request = await _unitOfWork.Repository<WorkRequest>().GetById(r => r.Id == requestId && !r.IsApproved && !r.IsCancelled && r.LeadId == leadId).FirstOrDefaultAsync();
            
            if (request == null)
            {
                return new OperationResult { Success = false, Message = "Request not found." };
            }

            request.IsCancelled = true;
            _unitOfWork.Repository<WorkRequest>().Update(request);
            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = "Request cancelled successfully." };
        }


        // employee submits the hours he worked today 
        public async Task<OperationResult> SubmitWorkHours(string employeeId, int workHours)
        {
            const int normalWorkHours = 8;
            const int overtimeThreshold = 3;

            DateTime currentDate = DateTime.UtcNow.Date;

            
            var approvedRequest = await _unitOfWork.Repository<WorkRequest>()
                .GetByCondition(wr => wr.EmployeeId == employeeId && wr.RequestDate == currentDate && wr.IsApproved)
                .FirstOrDefaultAsync();

            if (approvedRequest == null)
            {
                return new OperationResult { Success = false, Message = "No approved request for working on this date." };
            }

            int overtimeHours = workHours - normalWorkHours;
            bool earnedReplacementDay = false;

            
            if (overtimeHours >= overtimeThreshold || approvedRequest.RequestType == WorkRequestType.Weekend || approvedRequest.RequestType == WorkRequestType.Holiday)
            {
                var replacementId = await _unitOfWork.Repository<LeaveType>()
                    .GetByCondition(lt => lt.Name == "Replacement")
                    .Select(lt => lt.Id)
                    .FirstOrDefaultAsync();

                var replacementAllocation = await _unitOfWork.Repository<LeaveAllocation>()
                    .GetByCondition(la => la.EmployeeId == employeeId && la.LeaveTypeId == replacementId)
                    .FirstOrDefaultAsync();

                if (replacementId == 0 || replacementAllocation == null)
                {
                    return new OperationResult { Success = false, Message = "Leave Type/Leave Allocation missing." };
                }

                replacementAllocation.NumberOfDays += 1;
                earnedReplacementDay = true;

                _unitOfWork.Repository<LeaveAllocation>().Update(replacementAllocation);
            }

            var workLog = new WorkLog
            {
                EmployeeId = employeeId,
                WorkDate = currentDate,
                HoursWorked = workHours,
                IsProcessed = true
            };

            _unitOfWork.Repository<WorkLog>().Create(workLog);
            _unitOfWork.Complete();

            return new OperationResult
            {
                Success = true,
                Message = earnedReplacementDay ? "You have earned a bonus replacement day. Check your balance." : "Submitted work hours successfully."
            };

        }


        public async Task<LeaveAllocationDto> GetEmployeeLeaveAllocation(string employeeId, int leaveTypeId)
        {
            var leaveAllocation = await _unitOfWork.Repository<LeaveAllocation>().GetByCondition(la => la.EmployeeId == employeeId && la.LeaveTypeId == leaveTypeId && la.Period == DateTime.UtcNow.Year).FirstOrDefaultAsync();

            if (leaveAllocation == null) return null;

            return new LeaveAllocationDto
            {
                Id = leaveAllocation.Id,
                EmployeeId = leaveAllocation.EmployeeId,
                LeaveTypeId = leaveAllocation.LeaveTypeId,
                NumberOfDays = leaveAllocation.NumberOfDays,
                DateCreated = leaveAllocation.DateCreated,
                Period = leaveAllocation.Period,
                DaysFromPreviousYear = leaveAllocation.DaysFromPreviousYear

            };
        }


        public async Task<OperationResult> GetEmployeeLeaveRequests(string employeeId)
        {
            var employeeLeaveRequests = await _unitOfWork.Repository<LeaveRequest>().GetByCondition(lr => lr.RequestingEmployeeId == employeeId).ToListAsync();

            if (employeeLeaveRequests == null) return new OperationResult { Success = false, Message = "You have not made any Leave Request."};

            var allEmployeeRequests = employeeLeaveRequests.Select(lr => new LeaveRequestDto
            {
                Id = lr.Id,
                ReportedToId = lr.ApprovedById,
                RequestedById = lr.RequestingEmployeeId,
                StartDate = lr.StartDate,
                EndDate = lr.EndDate,
                LeaveTypeId = lr.LeaveTypeId,
                RequestsComments = lr.RequestComments,
                Approved = lr.Approved,
                Cancelled = lr.Cancelled,
                DateActioned = lr.DateActioned,
                ReasonForCancelation = lr.ReasonForCancelation
            }).ToList();
                

            return new OperationResult { Success = true, Data = allEmployeeRequests };

        }


        public async Task<OperationResult> MakeLeaveRequest(string employeeId, LeaveRequestCreateDto leaveRequest)
        {
            OperationResult operationResult;

            var exisitingEmployee = await _unitOfWork.Repository<Employee>().GetByCondition(e => e.Id == employeeId && e.Position == "Employee" && e.ReportsToId != null).Include(e => e.Manager).FirstOrDefaultAsync();
            var existingLeaveType = await _unitOfWork.Repository<LeaveType>().GetById(lt => lt.Id == leaveRequest.LeaveTypeId).FirstOrDefaultAsync();

            if (existingLeaveType == null || exisitingEmployee == null)
            { 
                return new OperationResult
                {
                    Success = false,
                    Message = "Employee or Leave Type doesn't exist."
                };
            }


            var todayDate = DateTime.UtcNow; 

            if (!LeaveTypeHelper.ValidDateRange(leaveRequest.StartDate, leaveRequest.EndDate))  return new OperationResult { Success = false, Message = "Invalid Date"};


            var daysRequested = new List<DateTime>();

            for (var date = leaveRequest.StartDate.Date; date <= leaveRequest.EndDate.Date; date = date.AddDays(1))
            {
                daysRequested.Add(date);
            }

            var holidays = await _unitOfWork.Repository<Holiday>().GetAll().ToListAsync();

            var finalDaysRequested = holidays.Any() 
                ? LeaveTypeHelper.ProcessDatesThatAreNotHolidays(daysRequested, holidays)
                : daysRequested.Where(day => day.DayOfWeek != DayOfWeek.Sunday && day.DayOfWeek != DayOfWeek.Saturday).ToList();

            var totalDaysRequested = finalDaysRequested.Count;  


            var employeeLeaveAllocation = await _unitOfWork.Repository<LeaveAllocation>().GetByCondition(la => la.EmployeeId == employeeId && la.LeaveTypeId == existingLeaveType.Id).FirstOrDefaultAsync();

            if (employeeLeaveAllocation == null) return new OperationResult { Success = false, Message = "No leave Allocation found for this employee."};

            
            var daysFromThisYear = employeeLeaveAllocation.NumberOfDays;

            if (existingLeaveType.Name == "Annual" || existingLeaveType.Name == "Replacement") 
            {
                var daysFromPreviousYear = employeeLeaveAllocation.DaysFromPreviousYear;
                operationResult = LeaveTypeHelper.ProcessLeaveRequest(daysFromPreviousYear, daysFromThisYear, finalDaysRequested, leaveRequest.StartDate, leaveRequest.EndDate, todayDate, totalDaysRequested);
            }else
            {
                if (totalDaysRequested <= daysFromThisYear)
                {
                    operationResult = new OperationResult() { Success = true, Message = "Request was made."};
                }
                else operationResult = new OperationResult() { Success = false, Message = $"You do not have enough days in your {existingLeaveType.Name} Leave Allocation Balance : {daysFromThisYear}."};
            }

            if (operationResult.Success)
            {
                var leaveRequestToBeCreated = new LeaveRequest
                {
                    RequestingEmployeeId = employeeId,
                    StartDate = leaveRequest.StartDate,
                    EndDate = leaveRequest.EndDate,
                    LeaveTypeId = leaveRequest.LeaveTypeId,
                    DateRequested = DateTime.UtcNow,
                    RequestComments = leaveRequest.RequestComments,
                    ApprovedById = exisitingEmployee.ReportsToId,
                };

                _unitOfWork.Repository<LeaveRequest>().Create(leaveRequestToBeCreated);
                _unitOfWork.Complete();

                // SEND AN EMAIL TO THE TEAM LEAD

                //string projectDirectory = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.FullName);
                string templatePath = Path.Combine("C:\\Users\\Admin\\Desktop\\LMS-master\\LMS-master\\Infrastructure\\", "Templates", "Message.html");

                
                //templatePath = Path.GetFullPath(templatePath);

                string emailContent = await File.ReadAllTextAsync(templatePath);

                emailContent = emailContent.Replace("{{teamLeadName}}", exisitingEmployee.Manager.Firstname + " " + exisitingEmployee.Manager.Lastname)
                                           .Replace("{{employeeName}}", exisitingEmployee.Firstname + " " + exisitingEmployee.Lastname)
                                           .Replace("{{startDate}}", leaveRequest.StartDate.Date.ToString())
                                           .Replace("{{endDate}}", leaveRequest.EndDate.Date.ToString());

                try
                {
                    await _emailService.SendEmailAsync("team.lead@life.gjirafa.com", "Time Off Request", emailContent);
                }catch
                {
                    return operationResult;
                }
            }

            return operationResult;

        }


        public async Task<OperationResult> DeleteLeaveRequest(string employeeId, int requestId)
        {
            var requestToBeDeleted = await _unitOfWork.Repository<LeaveRequest>()
                                           .GetByCondition(lr => lr.Id == requestId &&
                                                           lr.RequestingEmployeeId == employeeId &&
                                                           !lr.Approved && !lr.Cancelled &&
                                                           lr.DateRequested.Year == DateTime.UtcNow.Year).FirstOrDefaultAsync();

            if (requestToBeDeleted == null) return new OperationResult { Success = false, Message = "Invalid request." };

            _unitOfWork.Repository<LeaveRequest>().Delete(requestToBeDeleted);
            _unitOfWork.Complete();

            return new OperationResult
            {
                Success = true,
                Message = $"You have deleted the request with Id: {requestToBeDeleted.Id}, which you have made on: {requestToBeDeleted.DateRequested}. " +
                          $"Notice you can only delete requests which still haven't been procedeed by your Team Lead."
            };
        }



        public async Task<OperationResult> GetRequestsReportedToTeamLead(string teamLeadId)
        {
            var leaveRequests = await _unitOfWork.Repository<LeaveRequest>().GetByCondition(lr => lr.ApprovedById == teamLeadId).ToListAsync();

            if (leaveRequests == null)  return new OperationResult { Success = false, Message = "Your employees have not made any leave requests."};

            var leaveRequestDtos = leaveRequests.Select(lr => new LeaveRequestDto
            {
                Id = lr.Id,
                RequestedById = lr.RequestingEmployeeId,
                ReportedToId = lr.ApprovedById,
                StartDate = lr.StartDate,
                EndDate = lr.EndDate,
                LeaveTypeId = lr.LeaveTypeId,
                RequestsComments = lr.RequestComments,
                Approved = lr.Approved,
                Cancelled = lr.Cancelled,
                DateActioned = lr.DateActioned,
                ReasonForCancelation = lr.ReasonForCancelation
            }).ToList();

            return new OperationResult { Success = true, Data = leaveRequestDtos};
        }


        public async Task<OperationResult> ApproveLeaveRequest(int id, string teamLeadId)
        {
            var requestToApprove = await _unitOfWork.Repository<LeaveRequest>().GetByCondition(lr => lr.Id == id && lr.ApprovedById == teamLeadId && !lr.Approved && !lr.Cancelled && lr.DateRequested.Year == DateTime.UtcNow.Year).FirstOrDefaultAsync();

            if (requestToApprove == null) return new OperationResult() { Success = false, Message = "This Leave Request does not exist."};

            var leaveAllocationToUpdate = await _unitOfWork.Repository<LeaveAllocation>().GetByCondition(la => la.EmployeeId == requestToApprove.RequestingEmployeeId && la.LeaveTypeId == requestToApprove.LeaveTypeId)
                                                 .Include(la => la.LeaveType)
                                                 .FirstOrDefaultAsync();

            var daysRequestedForVacation = new List<DateTime>();

            for (var date = requestToApprove.StartDate.Date; date <= requestToApprove.EndDate.Date; date = date.AddDays(1))
            {
                daysRequestedForVacation.Add(date);
            }

            var holidays = await _unitOfWork.Repository<Holiday>().GetAll().ToListAsync();

            var finalDatesRequested = holidays.Any()
                ? LeaveTypeHelper.ProcessDatesThatAreNotHolidays(daysRequestedForVacation, holidays)
                : daysRequestedForVacation.Where(day => day.DayOfWeek != DayOfWeek.Sunday && day.DayOfWeek != DayOfWeek.Saturday).ToList();
 

            var currentYear = DateTime.UtcNow.Year;
            
            if (leaveAllocationToUpdate.LeaveType.Name == "Annual" || leaveAllocationToUpdate.LeaveType.Name == "Replacement")
            {
                // before 1st of july
                if (requestToApprove.EndDate.Date < new DateTime(currentYear, 7, 1).Date) 
                {
                    leaveAllocationToUpdate.DaysFromPreviousYear -= finalDatesRequested.Count;

                    _unitOfWork.Repository<LeaveAllocation>().Update(leaveAllocationToUpdate);
                }
                // after 1st of july
                else if (requestToApprove.StartDate.Date >= new DateTime(currentYear, 7, 1).Date)
                {
                    leaveAllocationToUpdate.NumberOfDays -= finalDatesRequested.Count;

                    _unitOfWork.Repository<LeaveAllocation>().Update(leaveAllocationToUpdate);
                }
                // (..., 1, ...)
                else
                {
                    int daysBeforeFirstJuly = finalDatesRequested.Count(day => day.Date < new DateTime(currentYear, 7, 1).Date);
                    int daysOnOrAfterFirstJuly = finalDatesRequested.Count(day => day.Date >= new DateTime(currentYear, 7, 1).Date);

                    leaveAllocationToUpdate.DaysFromPreviousYear -= daysBeforeFirstJuly;
                    leaveAllocationToUpdate.NumberOfDays -= daysOnOrAfterFirstJuly;

                    _unitOfWork.Repository<LeaveAllocation>().Update(leaveAllocationToUpdate);
                }
            }
            else
            {
                leaveAllocationToUpdate.NumberOfDays -= finalDatesRequested.Count;

                _unitOfWork.Repository<LeaveAllocation>().Update(leaveAllocationToUpdate);
            }

            requestToApprove.Approved = true;
            requestToApprove.DateActioned = DateTime.UtcNow;

            _unitOfWork.Repository<LeaveRequest>().Update(requestToApprove);

            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = $"You have approved Leave Request with Id: {requestToApprove.Id} for Employee with Id: {requestToApprove.RequestingEmployeeId}"};

        }


        public async Task<OperationResult> CancelRequest(int id, string teamLeadId, string reasonForCancelation)
        {
            var requestToCancel = await _unitOfWork.Repository<LeaveRequest>().GetByCondition(lr => lr.Id == id && lr.ApprovedById == teamLeadId && !lr.Approved && !lr.Cancelled && lr.DateRequested.Year == DateTime.UtcNow.Year).FirstOrDefaultAsync();

            if (requestToCancel == null) return new OperationResult { Success = false, Message = "Please make sure you have got the right request." };

            requestToCancel.Cancelled = true;
            requestToCancel.ReasonForCancelation = reasonForCancelation;
            requestToCancel.DateActioned = DateTime.UtcNow;

            _unitOfWork.Repository<LeaveRequest>().Update(requestToCancel);
            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = $"You have canceled leave request with Id: {requestToCancel.Id} for employee with Id: {requestToCancel.RequestingEmployeeId}" };
        }

    }
}
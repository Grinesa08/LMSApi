using EcommerceDomain.LeaveAllovations;
using EcommerceDomain.LeaveTypes;
using LMS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace EcommerceApplication.BackgroundUseCases.MonthlyUpdate
{
    public class MonthlyLeaveAllocation : IMonthlyLeaveAllocation
    {
        private readonly IUnitOfWork _unitOfWork;

        public MonthlyLeaveAllocation (IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task UpdateDefaultDaysEachMonth()
        {
            // when an employee is assigned to a team lead then leave allocations of each leave type are automatically created for that employee
            // thats why we directly retrieve leave allocations (no need for other entities), if an employee is working -> he has personal leave allocations of all types
            
            var annualLeaveId = await _unitOfWork.Repository<LeaveType>().GetByCondition(lt => lt.Name == "Annual").Select(lt => lt.Id).FirstOrDefaultAsync();
            var annualLeaveAllocations = await _unitOfWork.Repository<LeaveAllocation>().GetByCondition(la => la.LeaveTypeId == annualLeaveId).ToListAsync();

            if (annualLeaveAllocations == null || !annualLeaveAllocations.Any() || annualLeaveId == 0) return;

            foreach (var annualLeaveAllocation in annualLeaveAllocations)
            {
                annualLeaveAllocation.NumberOfDays += 2;
                _unitOfWork.Repository<LeaveAllocation>().Update(annualLeaveAllocation);
            }

            _unitOfWork.Complete();
        }
    }
}

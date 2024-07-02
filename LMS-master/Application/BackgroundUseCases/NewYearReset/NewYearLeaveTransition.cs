using EcommerceDomain.LeaveAllovations;
using LMS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApplication.BackgroundUseCases.NewYearReset
{
    public class NewYearLeaveTransition : INewYearLeaveTransition
    {
        private readonly IUnitOfWork _unitOfWork;

        public NewYearLeaveTransition(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }   

        public async Task ApplyNewYearTransition()
        {
            var leaveAllocations = await _unitOfWork.Repository<LeaveAllocation>()
                                                    .GetAll()
                                                    .Include(la => la.LeaveType)
                                                    .ToListAsync();
            
            foreach (var leaveAllocation in leaveAllocations)
            {
                if (leaveAllocation.LeaveType.Name == "Annual")
                {
                    leaveAllocation.DaysFromPreviousYear = leaveAllocation.NumberOfDays;
                }

                if (leaveAllocation.LeaveType.Name == "Replacement")
                {
                    if (leaveAllocation.NumberOfDays > 5) leaveAllocation.DaysFromPreviousYear = 5;

                    leaveAllocation.DaysFromPreviousYear = leaveAllocation.NumberOfDays;
                }

                var currentYear = DateTime.Now.Year;
                var resetDays = leaveAllocation.LeaveType.Name == "Sick" ? 20 : leaveAllocation.LeaveType.Name == "Unpaid" ? 10 : 0;

                leaveAllocation.NumberOfDays = resetDays;
                leaveAllocation.Period = currentYear;

                _unitOfWork.Repository<LeaveAllocation>().Update(leaveAllocation);
            }

            _unitOfWork.Complete(); 
        }
    }
}
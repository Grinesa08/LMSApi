using EcommerceDomain.LeaveAllovations;
using EcommerceDomain.LeaveTypes;
using LMS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceApplication.BackgroundUseCases.JulyCutOff
{
    public class JulyCutoffJob : IJulyCutoffJob
    {
        private readonly IUnitOfWork _unitOfWork;

        public JulyCutoffJob(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }   

        public async Task ApplyJulyCutoff()
        {
            // krejt leave allocations bohen update ne vit te ri, qata ska kusht mi marr me current year
            var annualLeaveId = await _unitOfWork.Repository<LeaveType>().GetByCondition(l => l.Name == "Annual").Select(al => al.Id).FirstOrDefaultAsync();
            var replacementLeaveId = await _unitOfWork.Repository<LeaveType>().GetByCondition(l => l.Name == "Replacement").Select(al => al.Id).FirstOrDefaultAsync();
            var leaveAllocations = await _unitOfWork.Repository<LeaveAllocation>().GetByCondition(la => la.LeaveTypeId == annualLeaveId || la.LeaveTypeId == replacementLeaveId).ToListAsync();

            foreach (var leaveAllocation in leaveAllocations)
            {
                leaveAllocation.DaysFromPreviousYear = 0;
                _unitOfWork.Repository<LeaveAllocation>().Update(leaveAllocation);
            }

            _unitOfWork.Complete();
        }
    }
}

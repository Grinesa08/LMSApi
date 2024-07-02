using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceApplication.BackgroundUseCases.MonthlyUpdate
{
    public interface IMonthlyLeaveAllocation
    {
        Task UpdateDefaultDaysEachMonth();
    }
}

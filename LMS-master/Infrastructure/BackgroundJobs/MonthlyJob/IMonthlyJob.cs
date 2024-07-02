using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceInfrastructure.BackgroundJobs.MonthlyJob
{
    public interface IMonthlyJob
    {
        Task UpdateDefaultDaysEachMonth();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceInfrastructure.BackgroundJobs.AnnualJob
{
    public interface IAnnualJob
    {
        Task ApplyNewYearTransition();
    }
}

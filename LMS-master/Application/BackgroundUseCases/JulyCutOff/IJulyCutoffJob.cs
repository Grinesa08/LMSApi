using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceApplication.BackgroundUseCases.JulyCutOff
{
    public interface IJulyCutoffJob
    {
        Task ApplyJulyCutoff();
    }
}

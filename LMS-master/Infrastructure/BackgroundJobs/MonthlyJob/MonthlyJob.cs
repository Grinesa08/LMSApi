using EcommerceApplication.BackgroundUseCases.MonthlyUpdate;

namespace EcommerceInfrastructure.BackgroundJobs.MonthlyJob
{
    public class MonthlyJob : IMonthlyJob
    {
        private readonly IMonthlyLeaveAllocation _monthlyLeaveAllocation;

        public MonthlyJob(IMonthlyLeaveAllocation monthlyLeaveAllocation)
        {
            _monthlyLeaveAllocation = monthlyLeaveAllocation;
        }

        public async Task UpdateDefaultDaysEachMonth()
        {
            await _monthlyLeaveAllocation.UpdateDefaultDaysEachMonth();
        }
    }
}

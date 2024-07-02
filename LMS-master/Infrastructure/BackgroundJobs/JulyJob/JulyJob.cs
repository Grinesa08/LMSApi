using EcommerceApplication.BackgroundUseCases.JulyCutOff;

namespace EcommerceInfrastructure.BackgroundJobs.JulyJob
{
    public class JulyJob : IJulyJob
    {
        private readonly IJulyCutoffJob _julyCutoffJob;

        public JulyJob(IJulyCutoffJob julyCutoffJob)
        {
            _julyCutoffJob = julyCutoffJob;
        }

        public async Task ApplyJulyCutoff()
        {
            await _julyCutoffJob.ApplyJulyCutoff();
        }
    }
}

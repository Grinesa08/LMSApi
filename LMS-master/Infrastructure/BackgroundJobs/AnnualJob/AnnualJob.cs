using EcommerceApplication.BackgroundUseCases.NewYearReset;


namespace EcommerceInfrastructure.BackgroundJobs.AnnualJob
{
    public class AnnualJob : IAnnualJob
    {
        private readonly INewYearLeaveTransition _newYearLeaveTransition;

        public AnnualJob(INewYearLeaveTransition newYearLeaveTransition)
        {
            _newYearLeaveTransition = newYearLeaveTransition;
        }

        public async Task ApplyNewYearTransition()
        {
            await _newYearLeaveTransition.ApplyNewYearTransition();
        }

    }
}

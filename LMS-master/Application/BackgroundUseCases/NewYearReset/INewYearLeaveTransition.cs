using System;
namespace EcommerceApplication.BackgroundUseCases.NewYearReset
{
    public interface INewYearLeaveTransition
    {
        Task ApplyNewYearTransition();
    }
}

using EcommerceApplication.Helpers;

namespace EcommerceApplication.Holidays
{
    public interface IHolidayService
    {
        Task<OperationResult> GetHolidays();
        Task<OperationResult> CreateHoliday(string name, DateTime date);
        Task<OperationResult> DeleteHoliday(int id);
    }
}

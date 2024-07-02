using EcommerceDomain.Holidays;

namespace EcommerceApplication.Helpers
{
    public static class LeaveTypeHelper
    {

        public static bool ValidDateRange(DateTime startDay, DateTime endDay)
        {
            var today = DateTime.UtcNow.Date;
            return startDay.Date <= endDay.Date
                && startDay.Date > today
                && startDay.Year == today.Year
                && endDay.Year == today.Year;
        }

        public static List<DateTime> ProcessDatesThatAreNotHolidays(List<DateTime> daysRequested, List<Holiday> holidays)
        {
            return daysRequested.Where(day => !holidays.Any(holiday => holiday.Date == day.Date) && day.DayOfWeek != DayOfWeek.Saturday && day.DayOfWeek != DayOfWeek.Sunday).ToList();
        }

        public static OperationResult ProcessLeaveRequest(int daysFromPreviousYear, int daysFromThisYear, List<DateTime> finalDaysRequested, DateTime startDate, DateTime endDate, DateTime todayDate, int totalDaysRequested)
        {
            OperationResult operationResult;
            if (endDate.Date < new DateTime(todayDate.Year, 7, 1).Date)
            {
                if (daysFromPreviousYear >= totalDaysRequested)
                {
                    operationResult = new OperationResult { Success = true, Message = "Request was made." };
                }
                else operationResult = new OperationResult { Success = false, Message = $"You do not have enough accumulated days from previous year in you Leave balance {daysFromPreviousYear}." };
            }
            else if (startDate.Date >= new DateTime(todayDate.Year, 7, 1).Date)
            {
                if (daysFromThisYear >= totalDaysRequested)
                {
                    operationResult = new OperationResult { Success = true, Message = "Request was made." };
                }
                else operationResult = new OperationResult { Success = false, Message = $"You do not have enough accumulated days from this year in you Leave balance {daysFromThisYear}." };
            }
            else
            {
                int daysBeforeFirstJuly = finalDaysRequested.Count(day => day.Date < new DateTime(todayDate.Year, 7, 1).Date);
                int daysOnOrAfterFirstJuly = finalDaysRequested.Count(day => day.Date >= new DateTime(todayDate.Year, 7, 1).Date);

                //foreach (var day in finalDaysRequested)
                //{
                //    if (day.Date < new DateTime(todayDate.Year, 7, 1).Date)
                //    {
                //        daysBeforeFirstJuly++;
                //    }
                //    else daysOnOrAfterFirstJuly++;
                //}

                if (daysBeforeFirstJuly <= daysFromPreviousYear && daysOnOrAfterFirstJuly <= daysFromThisYear)
                {
                    operationResult = new OperationResult { Success = true, Message = "Request was made." };

                }
                else if (daysBeforeFirstJuly <= daysFromPreviousYear && !(daysOnOrAfterFirstJuly <= daysFromThisYear))
                {
                    operationResult = new OperationResult
                    {

                        Success = false,
                        Message = $"Please consider rearranging the days you've choosen for your vacation.\n " +
                                  $"You have total accumulated days from previous year: {daysFromPreviousYear}. And that works fine considering you're requesting: {daysBeforeFirstJuly} before 1st of July." +
                                  $"The thing is that after 1st of July you are requesting: {daysOnOrAfterFirstJuly} days of vacation. Which raises an issue considering your total accumulated days: {daysFromThisYear} from this year." +
                                  $"Please try to make an adjusment with your request in order for it to be considered."
                    };
                }
                else if (!(daysBeforeFirstJuly <= daysFromPreviousYear) && daysOnOrAfterFirstJuly <= daysFromThisYear)
                {
                    operationResult = new OperationResult
                    {

                        Success = false,
                        Message = $"Please consider rearranging the days you've choosen for your vacation.\n " +
                                  $"You have total accumulated days from this year: {daysFromThisYear}. And that works fine considering you're requesting: {daysOnOrAfterFirstJuly} after 1st of July." +
                                  $"The thing is that before 1st of July you are requesting: {daysBeforeFirstJuly} days of vacation. Which raises an issue considering your total accumulated : {daysFromPreviousYear} from previous year." +
                                  $"Please try to make an adjusment with your request in order for it to be considered."
                    };
                }
                else
                {
                    operationResult = new OperationResult
                    {

                        Success = false,
                        Message = $"Please consider rearranging the days you've choosen for your vacation.\n " +
                                  $"You have total accumulated days from this year: {daysFromThisYear}. And you're requesting: {daysOnOrAfterFirstJuly} after 1st of July." +
                                  $"Before 1st of July you are requesting: {daysBeforeFirstJuly} days of vacation. Which also raises an issue considering your total accumulated : {daysFromPreviousYear} from previous year." +
                                  $"Please try to make an adjusment with your request in order for it to be considered."
                    };
                }
            }

            return operationResult;
        }


    }
}

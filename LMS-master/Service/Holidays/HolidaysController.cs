using EcommerceApplication.Holidays;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceService.Holidays
{
    [ApiController]
    [Route("api/[controller]")]
    public class HolidaysController : ControllerBase
    {

        private readonly IHolidayService _holidayService;

        public HolidaysController (IHolidayService holidayService)
        {
            _holidayService = holidayService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetHolidays()
        {
            var result = await _holidayService.GetHolidays();

            if (!result.Success) return BadRequest(result.Message);

            return Ok(result.Data);
        }

        [Authorize(Roles = "HR")]
        [HttpPost("Add-Holiday")]
        public async Task<IActionResult> CreateHoliday(string name, DateTime date)
        {
            var result = await _holidayService.CreateHoliday(name, date);

            if (!result.Success) return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [Authorize(Roles = "HR")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteHoliday(int id)
        {
            var result = await _holidayService.DeleteHoliday(id);

            if (!result.Success) return BadRequest(result.Message);
            
            return Ok(result.Message);
        }

    }
}

using EcommerceApplication.Helpers;
using EcommerceDomain.Holidays;
using LMS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceApplication.Holidays
{
    public class HolidayService : IHolidayService
    {
        private readonly IUnitOfWork _unitOfWork;

        public HolidayService (IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<OperationResult> GetHolidays()
        {
            var holidays = await _unitOfWork.Repository<Holiday>().GetAll().ToListAsync();

            if (holidays == null) return new OperationResult { Success = false, Message = "There is no holiday."};

            return new OperationResult { Success = true, Data = holidays};
        }


        public async Task<OperationResult> CreateHoliday(string name, DateTime date)
        {
            var exisitingHoliday = await _unitOfWork.Repository<Holiday>().GetByCondition(h => h.Name == name && h.Date.Date == date.Date).FirstOrDefaultAsync();

            if (exisitingHoliday == null) return new OperationResult { Success = false, Message = "This holiday already exists." };

            var createdHoliday = new Holiday
            {
                Name = name,
                Date = date
            };

            _unitOfWork.Repository<Holiday>().Create(createdHoliday);
            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = "Holiday created." };
        }


        public async Task<OperationResult> DeleteHoliday(int id)
        {
            var holidayToBeDeleted = await _unitOfWork.Repository<Holiday>().GetById(h => h.Id == id).FirstOrDefaultAsync();

            if (holidayToBeDeleted == null) return new OperationResult { Success = false, Message = $"Holiday with this Id: {id} does not exist."};

            _unitOfWork.Repository<Holiday>().Delete(holidayToBeDeleted);
            _unitOfWork.Complete();

            return new OperationResult { Success = true, Message = $"You deleted {holidayToBeDeleted.Name} Holiday with Id: {holidayToBeDeleted.Id}."};
        }
    }
}

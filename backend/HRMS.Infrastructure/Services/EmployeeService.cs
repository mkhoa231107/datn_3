using AutoMapper;
using HRMS.Application.DTOs.Employees;
using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS.Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly HRMSDbContext _context;
        private readonly IMapper _mapper;

        public EmployeeService(HRMSDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<EmployeeProfileDto> GetMyProfileAsync(int userId)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .Include(e => e.Contracts)
                .Include(e => e.BankAccounts)
                .Include(e => e.EmergencyContacts)
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employee == null)
            {
                throw new InvalidOperationException("Hồ sơ nhân viên không tồn tại");
            }

            var profileDto = _mapper.Map<EmployeeProfileDto>(employee);
            
            // Map current active contract if any
            var activeContract = employee.Contracts.FirstOrDefault(c => c.IsActive);
            if (activeContract != null)
            {
                profileDto.CurrentContract = _mapper.Map<EmployeeContractDto>(activeContract);
            }

            return profileDto;
        }

        public async Task UpdateMyProfileAsync(int userId, EmployeeUpdateDto dto)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employee == null)
            {
                throw new InvalidOperationException("Hồ sơ nhân viên không tồn tại");
            }

            // Chỉ cập nhật các trường được phép
            employee.Phone = dto.Phone ?? employee.Phone;
            employee.Address = dto.Address ?? employee.Address;
            employee.CurrentAddress = dto.CurrentAddress ?? employee.CurrentAddress;
            employee.Avatar = dto.Avatar ?? employee.Avatar;
            employee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}

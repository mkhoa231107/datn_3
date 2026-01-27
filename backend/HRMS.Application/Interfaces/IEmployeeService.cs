using System.Threading.Tasks;
using HRMS.Application.DTOs.Employees;

namespace HRMS.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<EmployeeProfileDto> GetMyProfileAsync(int userId);
        Task UpdateMyProfileAsync(int userId, EmployeeUpdateDto dto);
    }
}

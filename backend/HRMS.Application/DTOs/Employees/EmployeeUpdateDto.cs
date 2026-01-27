namespace HRMS.Application.DTOs.Employees
{
    public class EmployeeUpdateDto
    {
        public string Phone { get; set; }
        public string Address { get; set; }
        public string? CurrentAddress { get; set; }
        public string? Avatar { get; set; }
    }
}

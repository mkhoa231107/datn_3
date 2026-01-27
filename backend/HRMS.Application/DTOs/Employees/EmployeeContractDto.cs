using System;

namespace HRMS.Application.DTOs.Employees
{
    public class EmployeeContractDto
    {
        public string ContractNumber { get; set; }
        public string ContractType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal BasicSalary { get; set; }
        public bool IsActive { get; set; }
    }
}

using System;
using System.Collections.Generic;
using HRMS.Domain.Enums;

namespace HRMS.Domain.Entities
{
    /// <summary>
    /// Employee entity - Nhân viên
    /// Core HR profile linked to User account (1:1)
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }
        
        // Basic Information
        public string EmployeeCode { get; set; }    // Mã nhân viên (VD: NV001)
        public string FullName { get; set; }        // Họ và tên đầy đủ
        public DateTime DateOfBirth { get; set; }   // Ngày sinh
        public string Gender { get; set; }          // Giới tính: "Nam", "Nữ", "Khác"
        public string? IdentityNumber { get; set; }  // CMND/CCCD
        public DateTime? IdentityDate { get; set; } // Ngày cấp CMND
        public string? IdentityPlace { get; set; }   // Nơi cấp CMND
        
        // Contact Information
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }         // Địa chỉ thường trú
        public string? CurrentAddress { get; set; }  // Địa chỉ tạm trú
        
        // Employment Information
        public DateTime JoinDate { get; set; }      // Ngày vào làm
        public DateTime? LeaveDate { get; set; }    // Ngày nghỉ việc
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Probation;
        
        // Organization relationships
        public int OrganizationId { get; set; }
        public Organization Organization { get; set; }
        
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        
        public int PositionId { get; set; }
        public Position Position { get; set; }
        
        // Manager relationship (self-referencing)
        public int? ManagerId { get; set; }
        public Employee Manager { get; set; }
        public ICollection<Employee> Subordinates { get; set; }
        
        // User account relationship (1:1)
        public int? UserId { get; set; }
        public User User { get; set; }
        
        // Additional info
        public string? Avatar { get; set; }          // URL ảnh đại diện
        public string? TaxCode { get; set; }         // Mã số thuế cá nhân
        public string? SocialInsuranceNumber { get; set; } // Số sổ BHXH
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<EmployeeContract> Contracts { get; set; }
        public ICollection<EmployeeBankAccount> BankAccounts { get; set; }
        public ICollection<EmployeeEmergencyContact> EmergencyContacts { get; set; }
        public ICollection<Department> ManagedDepartments { get; set; }
    }
}

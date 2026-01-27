using System;
using HRMS.Domain.Enums;

namespace HRMS.Domain.Entities
{
    /// <summary>
    /// Employee Contract - Hợp đồng lao động
    /// </summary>
    public class EmployeeContract
    {
        public int Id { get; set; }
        
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
        
        public string ContractNumber { get; set; }  // Số hợp đồng
        public ContractType ContractType { get; set; }
        
        public DateTime StartDate { get; set; }     // Ngày bắt đầu
        public DateTime? EndDate { get; set; }      // Ngày kết thúc (null nếu vô thời hạn)
        
        public decimal BasicSalary { get; set; }    // Lương cơ bản
        public string JobDescription { get; set; }  // Mô tả công việc
        public string WorkLocation { get; set; }    // Địa điểm làm việc
        
        public bool IsActive { get; set; } = true;  // Hợp đồng còn hiệu lực
        
        public string SignedBy { get; set; }        // Người ký (đại diện công ty)
        public DateTime? SignedDate { get; set; }   // Ngày ký
        
        public string? AttachmentUrl { get; set; }   // Link file scan hợp đồng
        public string? Notes { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}

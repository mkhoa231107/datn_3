using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AutoMapper;
using HRMS.Application.DTOs.Contract;
using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using MiniSoftware;

namespace HRMS.Infrastructure.Services
{
    public class ContractService : IContractService
    {
        private readonly HRMSDbContext _context;
        private readonly IMapper _mapper;

        public ContractService(HRMSDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> CreateContractAsync(ContractCreateDto dto)
        {
            if (dto.EndDate.HasValue && dto.EndDate <= dto.StartDate)
            {
                throw new ArgumentException("Ngày kết thúc phải sau ngày bắt đầu.");
            }

            var contract = _mapper.Map<EmployeeContract>(dto);
            
            _context.EmployeeContracts.Add(contract);
            await _context.SaveChangesAsync();
            
            return contract.Id;
        }

        public async Task<(byte[] FileContent, string FileName)> ExportContractToWordAsync(int contractId, string templatePath)
        {
            var contract = await _context.EmployeeContracts
                .Include(c => c.Employee)
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null)
            {
                throw new KeyNotFoundException("Không tìm thấy hợp đồng.");
            }

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException("Không tìm thấy file mẫu tại: " + templatePath);
            }

            var value = new Dictionary<string, object>
            {
                ["SignedDate"] = contract.SignedDate?.ToString("dd/MM/yyyy") ?? "...",
                ["ContractType"] = GetContractTypeName(contract.ContractType),
                ["ContractNumber"] = contract.ContractNumber,
                ["SignedBy"] = contract.SignedBy ?? "...",
                ["FullName"] = contract.Employee.FullName,
                ["IdentityNumber"] = contract.Employee.IdentityNumber ?? "...",
                ["Address"] = contract.Employee.Address ?? "...",
                ["JobDescription"] = contract.JobDescription ?? "...",
                ["WorkLocation"] = contract.WorkLocation ?? "...",
                ["StartDate"] = contract.StartDate.ToString("dd/MM/yyyy"),
                ["EndDate"] = contract.EndDate?.ToString("dd/MM/yyyy") ?? "Vô thời hạn",
                ["BasicSalary"] = contract.BasicSalary.ToString("N0") + " VNĐ",
                ["Notes"] = contract.Notes ?? "Không có"
            };

            using var memoryStream = new MemoryStream();
            MiniWord.SaveAsByTemplate(memoryStream, templatePath, value);
            
            string fileName = $"HopDong_{contract.Employee.FullName.Replace(" ", "_")}_{contract.ContractNumber.Replace("/", "-")}.docx";
            
            return (memoryStream.ToArray(), fileName);
        }

        private string GetContractTypeName(HRMS.Domain.Enums.ContractType type)
        {
            return type switch
            {
                HRMS.Domain.Enums.ContractType.Probation => "Thử việc",
                HRMS.Domain.Enums.ContractType.FixedTerm => "Xác định thời hạn",
                HRMS.Domain.Enums.ContractType.Indefinite => "Không xác định thời hạn",
                HRMS.Domain.Enums.ContractType.Seasonal => "Thời vụ",
                HRMS.Domain.Enums.ContractType.PartTime => "Bán thời gian",
                _ => type.ToString()
            };
        }
    }
}

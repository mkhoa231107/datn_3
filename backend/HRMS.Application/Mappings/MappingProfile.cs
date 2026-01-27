using AutoMapper;
using HRMS.Application.DTOs.Auth;
using HRMS.Application.DTOs.Contract;
using HRMS.Application.DTOs.Jobs;
using HRMS.Application.DTOs.Employees;
using HRMS.Domain.Entities;
using System.Linq;

namespace HRMS.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // USER & AUTH MAPPINGS
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Roles,
                    opt => opt.MapFrom(src => src.UserRoles.Select(ur => ur.Role.RoleName).ToArray()));

            // CONTRACT MAPPINGS
            CreateMap<ContractCreateDto, EmployeeContract>()
                .ForMember(dest => dest.ContractType, opt => opt.MapFrom(src => (HRMS.Domain.Enums.ContractType)src.ContractTypeId));

            // JOB MAPPINGS
            CreateMap<JobCreateDto, JobAssignment>();
            CreateMap<JobAssignment, JobResponseDto>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.FullName))
                .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager.FullName))
                .ForMember(dest => dest.Updates, opt => opt.MapFrom(src => src.Updates));
            CreateMap<TaskUpdate, TaskUpdateDto>();

            // EMPLOYEE MAPPINGS
            CreateMap<Employee, EmployeeProfileDto>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.DepartmentName))
                .ForMember(dest => dest.PositionName, opt => opt.MapFrom(src => src.Position.PositionName))
                .ForMember(dest => dest.CurrentContract, opt => opt.Ignore()); // Sẽ được xử lý trong Service nếu cần

            CreateMap<EmployeeContract, EmployeeContractDto>()
                .ForMember(dest => dest.ContractType, opt => opt.MapFrom(src => src.ContractType.ToString()));
            
            CreateMap<EmployeeBankAccount, EmployeeBankAccountDto>();
            CreateMap<EmployeeEmergencyContact, EmergencyContactDto>();
        }
    }
}

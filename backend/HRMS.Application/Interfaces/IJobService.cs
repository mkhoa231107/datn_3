using System.Collections.Generic;
using System.Threading.Tasks;
using HRMS.Application.DTOs.Jobs;

namespace HRMS.Application.Interfaces
{
    public interface IJobService
    {
        Task<int> CreateJobAsync(int managerId, JobCreateDto dto);
        Task<IEnumerable<JobResponseDto>> GetEmployeeTasksAsync(int employeeId);
        Task<IEnumerable<JobResponseDto>> GetManagerTasksAsync(int managerId);
        Task<JobResponseDto> GetJobByIdAsync(int jobId);
        Task UpdateProgressAsync(int employeeId, int jobId, JobUpdateProgressDto dto);
        Task EvaluateJobAsync(int managerId, int jobId, JobEvaluationDto dto);
    }
}

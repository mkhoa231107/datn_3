using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using HRMS.Application.DTOs.Jobs;
using HRMS.Application.Interfaces;
using HRMS.Domain.Entities;
using HRMS.Domain.Enums;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Services
{
    public class JobService : IJobService
    {
        private readonly HRMSDbContext _context;
        private readonly IMapper _mapper;

        public JobService(HRMSDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<int> CreateJobAsync(int managerId, JobCreateDto dto)
        {
            var job = _mapper.Map<JobAssignment>(dto);
            job.ManagerId = managerId;
            job.Status = Domain.Enums.TaskStatus.New;
            job.CreatedAt = DateTime.UtcNow;

            _context.JobAssignments.Add(job);
            await _context.SaveChangesAsync();
            return job.Id;
        }

        public async Task<IEnumerable<JobResponseDto>> GetEmployeeTasksAsync(int employeeId)
        {
            var jobs = await _context.JobAssignments
                .Include(j => j.Manager)
                .Include(j => j.Employee)
                .Include(j => j.Updates)
                .Where(j => j.EmployeeId == employeeId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<JobResponseDto>>(jobs);
        }

        public async Task<IEnumerable<JobResponseDto>> GetManagerTasksAsync(int managerId)
        {
            var jobs = await _context.JobAssignments
                .Include(j => j.Manager)
                .Include(j => j.Employee)
                .Include(j => j.Updates)
                .Where(j => j.ManagerId == managerId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<JobResponseDto>>(jobs);
        }

        public async Task<JobResponseDto> GetJobByIdAsync(int jobId)
        {
            var job = await _context.JobAssignments
                .Include(j => j.Manager)
                .Include(j => j.Employee)
                .Include(j => j.Updates)
                .FirstOrDefaultAsync(j => j.Id == jobId);

            if (job == null) throw new KeyNotFoundException("Không tìm thấy công việc.");

            return _mapper.Map<JobResponseDto>(job);
        }

        public async Task UpdateProgressAsync(int employeeId, int jobId, JobUpdateProgressDto dto)
        {
            var job = await _context.JobAssignments.FindAsync(jobId);
            if (job == null) throw new KeyNotFoundException("Không tìm thấy công việc.");
            if (job.EmployeeId != employeeId) throw new UnauthorizedAccessException("Bạn không có quyền cập nhật công việc này.");

            var update = new TaskUpdate
            {
                JobAssignmentId = jobId,
                UpdateContent = dto.Content,
                AttachmentUrl = dto.AttachmentUrl,
                UpdateTime = DateTime.UtcNow
            };

            job.CompletionPercentage = dto.CompletionPercentage;
            job.Status = Domain.Enums.TaskStatus.PendingReview;
            job.UpdatedAt = DateTime.UtcNow;

            _context.TaskUpdates.Add(update);
            await _context.SaveChangesAsync();
        }

        public async Task EvaluateJobAsync(int managerId, int jobId, JobEvaluationDto dto)
        {
            var job = await _context.JobAssignments.FindAsync(jobId);
            if (job == null) throw new KeyNotFoundException("Không tìm thấy công việc.");
            if (job.ManagerId != managerId) throw new UnauthorizedAccessException("Bạn không có quyền đánh giá công việc này.");

            job.EvaluationScore = dto.Score;
            job.Status = Domain.Enums.TaskStatus.Completed;
            job.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}

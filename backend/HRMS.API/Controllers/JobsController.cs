using System;
using System.Security.Claims;
using System.Threading.Tasks;
using HRMS.Application.DTOs.Jobs;
using HRMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [HttpPost]
        [Authorize(Roles = "DepartmentManager,Admin")]
        public async Task<IActionResult> CreateTask([FromBody] JobCreateDto dto)
        {
            try
            {
                var managerId = GetUserId();
                var id = await _jobService.CreateJobAsync(managerId, dto);
                return Ok(new { message = "Giao việc thành công", id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-tasks")]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<IActionResult> GetMyTasks()
        {
            var employeeId = GetUserId();
            var tasks = await _jobService.GetEmployeeTasksAsync(employeeId);
            return Ok(tasks);
        }

        [HttpGet("managed-tasks")]
        [Authorize(Roles = "DepartmentManager,Admin")]
        public async Task<IActionResult> GetManagedTasks()
        {
            var managerId = GetUserId();
            var tasks = await _jobService.GetManagerTasksAsync(managerId);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            try
            {
                var task = await _jobService.GetJobByIdAsync(id);
                return Ok(task);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/progress")]
        [Authorize(Roles = "Employee,Admin")]
        public async Task<IActionResult> UpdateProgress(int id, [FromBody] JobUpdateProgressDto dto)
        {
            try
            {
                var employeeId = GetUserId();
                await _jobService.UpdateProgressAsync(employeeId, id, dto);
                return Ok(new { message = "Cập nhật tiến độ thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/evaluate")]
        [Authorize(Roles = "DepartmentManager,Admin")]
        public async Task<IActionResult> Evaluate(int id, [FromBody] JobEvaluationDto dto)
        {
            try
            {
                var managerId = GetUserId();
                await _jobService.EvaluateJobAsync(managerId, id, dto);
                return Ok(new { message = "Đánh giá công việc thành công" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

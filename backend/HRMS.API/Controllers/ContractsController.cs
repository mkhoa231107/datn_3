using System;
using System.IO;
using System.Threading.Tasks;
using HRMS.Application.DTOs.Contract;
using HRMS.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "HrAdmin,Admin")]
    public class ContractsController : ControllerBase
    {
        private readonly IContractService _contractService;
        private readonly IWebHostEnvironment _env;

        public ContractsController(IContractService contractService, IWebHostEnvironment env)
        {
            _contractService = contractService;
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] ContractCreateDto dto)
        {
            try
            {
                var id = await _contractService.CreateContractAsync(dto);
                return Ok(new { message = "Thêm hợp đồng thành công", id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/export")]
        public async Task<IActionResult> ExportContract(int id)
        {
            try
            {
                // Template path: wwwroot/templates/thu_viec.docx
                // Future improvement: path = Path.Combine(_env.ContentRootPath, "wwwroot", "templates", $"{contractTypeName}.docx");
                string templatePath = Path.Combine(_env.ContentRootPath, "wwwroot", "templates", "thu_viec.docx");

                if (!System.IO.File.Exists(templatePath))
                {
                    return NotFound(new { message = "Không tìm thấy file mẫu hợp đồng." });
                }

                var (fileContent, fileName) = await _contractService.ExportContractToWordAsync(id, templatePath);

                return File(fileContent, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }
            catch (FileNotFoundException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}

using FinanceDashboardBackend.DTOs.FinancialRecords;
using FinanceDashboardBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinanceDashboardBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FinancialRecordsController : ControllerBase
    {
        private readonly FinancialRecordService _service;

        public FinancialRecordsController(FinancialRecordService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateFinancialRecordDto dto)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _service.CreateAsync(dto, userId);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Analyst,Viewer")]
        public async Task<IActionResult> GetAll([FromQuery] string? type, [FromQuery] string? category,
            [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var result = await _service.GetAllAsync(type, category, fromDate, toDate);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, UpdateFinancialRecordDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return Ok(new { message = result });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return Ok(new { message = result });
        }
    }
}
using Infrastructure.Features.EmployeeManagement;
using Microsoft.AspNetCore.Mvc;

namespace ClassicDryCleanApiProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Create(EmployeeDTO dto)
        {
            await _service.CreateAsync(dto);

            return Ok("Employee's Data Submitted Successfully.");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Employee's Data Deleted Successfully.");
        }
    }
}

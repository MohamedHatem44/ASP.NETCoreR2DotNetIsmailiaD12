using CompanySystem.BLL;
using CompanySystem.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CompanySystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        /*------------------------------------------------------------------*/
        private readonly IEmployeeManager _employeeManager;
        /*------------------------------------------------------------------*/
        public EmployeesController(IEmployeeManager employeeManager)
        {
            _employeeManager = employeeManager;
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<EmployeeReadDto>>>> GetAllAsync()
        {
            var result = await _employeeManager.GetAllEmployeesAsync();
            return Ok(result);
        }
        /*------------------------------------------------------------------*/
        // Get By Id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<EmployeeReadDto>>> GetById([FromRoute] int id)
        {
            var result = await _employeeManager.GetEmployeeByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public async Task<ActionResult<GeneralResult>> Create([FromBody] EmployeeCreateDto employeeCreateDto)
        {
            var result = await _employeeManager.CreateEmployeeAsync(employeeCreateDto);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        /*------------------------------------------------------------------*/
        // Delete
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _employeeManager.DeleteEmployeeAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
        /*------------------------------------------------------------------*/
    }
}

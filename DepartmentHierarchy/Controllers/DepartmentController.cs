using DepartmentHierarchy.Models.Dto;
using DepartmentHierarchy.Services;
using Microsoft.AspNetCore.Mvc;

namespace DepartmentHierarchy.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentController(IDepartmentService service) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(service.GetDepartmentHierarchy());
            }
            catch (FileNotFoundException)
            {
                return StatusCode(500, "The CSV data file was not found.");
            }
            catch (InvalidDataException)
            {
                return StatusCode(500, "Failed to parse CSV data file.");
            }
        }
    }
}

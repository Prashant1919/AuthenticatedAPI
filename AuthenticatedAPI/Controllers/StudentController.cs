using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticatedAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class StudentController : ControllerBase
    {
        [Authorize]
        [HttpGet("getStudents")]
        public IActionResult GetStudents()
        {
            var students = new[]
            {
                new{UserName="Prashant",Password="Ramesh" },
                new{UserName="Ram",Password="Ramesh"}
            };
            return Ok(students);
        }
        
    }
}

using Microsoft.AspNetCore.Mvc;
using SchoolManagement.API.Services;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly Logger _logger = new Logger();

    [HttpPost("register")]
    public IActionResult RegisterStudent(string name)
    {
        _logger.Log($"Registering student: {name}");
        return Ok($"Student {name} registered");
    }
}
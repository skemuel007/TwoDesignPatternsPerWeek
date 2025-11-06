using Microsoft.AspNetCore.Mvc;
using SchoolManagement.API.Services;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeacherController : ControllerBase
{
    private readonly Logger _logger = new Logger(); // Problem: every controller calls new Logger

    [HttpPost("assign")]
    public IActionResult AssignTeacher(string name)
    {
        _logger.Log($"Assigning teacher: {name}");
        return Ok($"Teacher {name} assigned");
    }
}
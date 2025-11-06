using Microsoft.AspNetCore.Mvc;
using SchoolManagement.API.Services;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeacherController : ControllerBase
{
    [HttpPost("assign")]
    public IActionResult AssignTeacher(string name)
    {
        Logger.Instance.Log($"Assigning teacher: {name}");
        return Ok($"Teacher {name} assigned");
    }
}
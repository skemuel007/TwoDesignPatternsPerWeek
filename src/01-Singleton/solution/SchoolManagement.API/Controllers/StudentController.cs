using Microsoft.AspNetCore.Mvc;
using SchoolManagement.API.Services;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{

    [HttpPost("register")]
    public IActionResult RegisterStudent(string name)
    {
        Logger.Instance.Log($"Registering student: {name}");
        return Ok($"Student {name} registered");
    }
}
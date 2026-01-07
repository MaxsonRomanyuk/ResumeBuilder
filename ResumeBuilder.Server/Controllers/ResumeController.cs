
using Microsoft.AspNetCore.Mvc;
using ResumeBuilder.Client.Models; 
[ApiController]
[Route("api/[controller]")]
public class ResumeController : ControllerBase
{
    [HttpPost("log")]
    public IActionResult LogResumeData([FromBody] ResumeData data)
    {
        Console.WriteLine("=== Получены данные резюме ===");
        Console.WriteLine($"Имя: {data.FullName}");
        Console.WriteLine($"Должность: {data.JobTitle}");
        Console.WriteLine($"Email: {data.Email}");
        Console.WriteLine($"Навыки: {string.Join(", ", data.HardSkills)}");
        // Добавьте другие поля по аналогии...

        return Ok("Данные получены на сервере");
    }
}
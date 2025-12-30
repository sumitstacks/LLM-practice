using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.Models;
using System.Text.Json;

namespace MyApp.Controllers
{
    [ApiController]
    public class LeavesController : Controller
    {
        [HttpGet("GetLeaves")]
        public IActionResult Index()
        {
            var jsonPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "jsons",
                "leavesData.json"
            );

            if (!System.IO.File.Exists(jsonPath))
            {
                return NotFound("leavesData.json file not found");
            }

            var jsonString = System.IO.File.ReadAllText(jsonPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var leavesData = JsonSerializer.Deserialize<List<EmployeeLeaves>>(jsonString, options);

            return Ok(leavesData);
        }

    }
}

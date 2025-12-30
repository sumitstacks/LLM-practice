using Microsoft.AspNetCore.Mvc;
using MyApp.Models;
using System.Text.Json;

namespace MyApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TechController : ControllerBase
    {
        private readonly ILogger<TechController> _logger;

        public TechController(ILogger<TechController> logger)
        {
            _logger = logger;
        }


        [HttpGet(Name = "GetTechs")]
        public IActionResult Get()
        {
            var jsonPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "jsons",
                "techData.json"
            );

            if (!System.IO.File.Exists(jsonPath))
            {
                return NotFound("techData.json file not found");
            }

            var jsonString = System.IO.File.ReadAllText(jsonPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var techData = JsonSerializer.Deserialize<List<TechTopics>>(jsonString, options);

            return Ok(techData);
        }
    }
}

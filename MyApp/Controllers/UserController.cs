using Microsoft.AspNetCore.Mvc;
using MyApp.Models;
using System.Text.Json;

namespace MyApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger)
        {
            _logger = logger;
        }


        [HttpGet(Name = "GetUsers")]
        public IActionResult Get()
        {
            var jsonPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "jsons",
                "userData.json"
            );

            if (!System.IO.File.Exists(jsonPath))
            {
                return NotFound("userData.json file not found");
            }

            var jsonString = System.IO.File.ReadAllText(jsonPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var userData = JsonSerializer.Deserialize<List<UserModel>>(jsonString, options);

            return Ok(userData);
        }
    }
}

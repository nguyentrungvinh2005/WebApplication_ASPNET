using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication_ASPNET.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize] // Yêu cầu đăng nhập cho tất cả các hành động trong Controller này
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        // QUYỀN XEM: Cả Admin và User đều có thể truy cập
        [HttpGet(Name = "GetWeatherForecast")]
        [Authorize(Policy = "UserAccess")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        // QUYỀN THÊM: Chỉ Admin
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Post([FromBody] WeatherForecast forecast)
        {
            // (Giả lập logic thêm mới)
            _logger.LogInformation("Admin đã thêm dữ liệu mới.");
            return Ok(new { message = "Dữ liệu đã được thêm bởi Admin" });
        }

        // QUYỀN SỬA: Chỉ Admin
        [HttpPut]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Put([FromBody] WeatherForecast forecast)
        {
            // (Giả lập logic cập nhật)
            _logger.LogInformation("Admin đã cập nhật dữ liệu.");
            return Ok(new { message = "Dữ liệu đã được cập nhật bởi Admin" });
        }

        // QUYỀN XÓA: Chỉ Admin
        [HttpDelete]
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Delete(int id)
        {
            // (Giả lập logic xóa)
            _logger.LogInformation("Admin đã xóa dữ liệu.");
            return Ok(new { message = "Dữ liệu đã được xóa bởi Admin" });
        }
    }

    // Model (Thêm vào đây cho dễ test)
    public class WeatherForecast
    {
        public DateOnly Date { get; set; }
        public int TemperatureC { get; set; }
        public string? Summary { get; set; }
    }
}
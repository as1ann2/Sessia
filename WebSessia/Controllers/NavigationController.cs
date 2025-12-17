using Microsoft.AspNetCore.Mvc;

namespace WebSessia.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                message = "API работает!",
                time = DateTime.Now,
                status = "OK"
            });
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("Всё работает отлично!");
        }

        [HttpGet("info")]
        public IActionResult Info()
        {
            return Ok(new
            {
                app = "WebSessia",
                version = "1.0",
                server = Environment.MachineName,
                url = $"{Request.Scheme}://{Request.Host}"
            });
        }
    }
}
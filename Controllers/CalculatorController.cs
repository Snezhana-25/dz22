using Microsoft.AspNetCore.Mvc;

namespace дз22.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        [HttpGet("add/{a}/{b}")]
        public IActionResult Add(double a, double b)
        {
            return Ok($"{a} + {b} = {a + b}");
        }

        [HttpGet("subtract/{a}/{b}")]
        public IActionResult Subtract(double a, double b)
        {
            return Ok($"{a} - {b} = {a - b}");
        }

        [HttpGet("multiply/{a}/{b}")]
        public IActionResult Multiply(double a, double b)
        {
            return Ok($"{a} * {b} = {a * b}");
        }

        [HttpGet("divide/{a}/{b}")]
        public IActionResult Divide(double a, double b)
        {
            if (b == 0) return BadRequest("Делить на ноль нельзя");
            return Ok($"{a} / {b} = {a / b}");
        }
    }
}
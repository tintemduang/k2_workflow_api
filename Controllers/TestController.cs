using Microsoft.AspNetCore.Mvc;

namespace K2WorkflowAPI.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                message = "K2 Workflow API is running",
                time = DateTime.Now
            });
        }
    }
}
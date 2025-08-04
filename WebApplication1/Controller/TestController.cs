using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Interfaces;

namespace WebApplication1.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IGreetingService greetingService;
        public TestController(IGreetingService _greetingService)
        {
            greetingService = _greetingService;
        }
        [HttpGet]   
        public string GetStr()
        {
            
            return greetingService.GetGreeting();
        }
    }
}

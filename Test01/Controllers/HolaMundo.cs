using Microsoft.AspNetCore.Mvc;

namespace Test01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HolaMundo : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "hola mundo!";
        }

}
}

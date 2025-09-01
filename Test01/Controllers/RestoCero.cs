using Microsoft.AspNetCore.Mvc;

namespace Test01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RestoCero : ControllerBase
    {
        [HttpGet("comparadorResto")]
        public ActionResult<string> CompararRestos(int num1, int num2)
        {
            if ((num1 % num2) == 0)
            {
                return "La división de " + num1 + " sobre " + num2 + " da como resultado " + (num1/num2) + " con un resto de " + (num1%num2);

            }
            else {
                return "la division de " +num1 + " sobre " + num2 + " no da como resto cero, sino " + (num1 % num2);
            }

        }

    }
}

using Microsoft.AspNetCore.Mvc;

namespace Test01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalculadoraController : ControllerBase
    {
        [HttpGet ("sumar")]
        public ActionResult<decimal> Sumar(decimal num1, decimal num2)
        {
            return num1 + num2;

        }

        [HttpGet("restar")]
        public ActionResult<decimal> Restar(decimal num1, decimal num2)
        {
            return num1 - num2;

        }

        [HttpGet("dividir")]
        public ActionResult<decimal> Dividir(decimal num1, decimal num2)
        {
            if (num2 == 0 )
            {
                return UnprocessableEntity("No se puede dividir por cero");
            }
            else
            {
                return num1 / num2;
            }

        }

        [HttpGet("multiplicar")]
        public ActionResult<decimal> Multiplicar(decimal num1, decimal num2)
        {
            return num1 * num2;

        }
    }
}

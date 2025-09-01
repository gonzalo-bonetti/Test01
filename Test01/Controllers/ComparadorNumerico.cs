using Microsoft.AspNetCore.Mvc;

namespace Test01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ComparadorNumerico : ControllerBase
    {
        [HttpGet("comparador")]
        public ActionResult<string> CompararNumeros(int num1, int num2, int num3)
        {
            int mayor = Math.Max(num1, Math.Max(num2, num3));
            return "El número mas grande es " + mayor;

          

        }

    }
}

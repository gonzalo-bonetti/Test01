using Microsoft.AspNetCore.Mvc;

namespace Test01.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HolaUsuario : ControllerBase
    {
        [HttpGet ("GetSaludo/{nombre}/{edad}")]
        public string Get(string nombre, int edad)
        {
            if (nombre.Equals("anacleto", StringComparison.OrdinalIgnoreCase))
            {
                return "Hola " + nombre + " tus papas perdieron una apuesta";
            }

            return edad switch
            {
                < 16 => "Hola " + nombre + " no podes votar, tu edad es: " + edad,
                >= 16 and <= 71 => "Hola " + nombre + " estas habilitado a votar. Tu edad es: " + edad,
                > 71 => "Hola " + nombre + " no estás obligado a votar, tu edad es: " + edad

            };
            
        }
    }
}

//si se llama "Anacleto" le salga un mensaje "creo que tus papas perdieron una apuesta"
//Ademàs tiene poner la edad de 0-20 jovencito de 21 a 60 - edad justa +60 algo de jubilado

// nombre + edad. Si el nombre es anacleto, que perdieron una apuesta
// 16-71 tenes que ir a votar, menos de 16 o mas de 71 no hace falta que votes
// cargar 3 numeros y que diga cuàl es el mayor de los tres.
// division que indique si el resto es cero, o no.
using LopezLuisQuiz.Control;
using LopezLuisQuiz.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LopezLuisQuiz.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonaControler : ControllerBase
    {
        private readonly Context _context;

        private readonly ILogger<WeatherForecastController> _logger;

        public PersonaControler(Context context)
        {
            _context = context;
        }

        [HttpGet(Name = "obtenerEdad")]
        public int GetEdad(string cedula)
        {
            var cli = _context.Cliente.FirstOrDefault(x => x.Cedula == cedula) ;

            if (cli.Cedula != null) 
            {
                var fecha = cli.FechaNac.Value.Year;
                var hoy =DateTime.Now.Year;

                var edad = hoy - fecha;

                
                return edad;


            }

            return 0;

        }
    }
}

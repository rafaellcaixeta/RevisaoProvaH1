using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Exercício.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartinhasController : ControllerBase
    {
        private static List<Models.Cartinhas> ListaCartinhas = new List<Models.Cartinhas>();

        [HttpPost]
        public IActionResult Criar([FromBody] Models.Cartinhas cartinhas)
        {
            if (cartinhas == null)
            {
                return BadRequest("Objeto cartinhas não pode ser nulo.");
            }

            ListaCartinhas.Add(cartinhas);
            return Ok(cartinhas);
        }

        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(ListaCartinhas);
        }
    }
}

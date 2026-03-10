using Microsoft.AspNetCore.Mvc;

namespace EscalasLouvor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoluntariosController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "ok",
                mensagem = "API de voluntários funcionando"
            });
        }
    }
}
using CasosDeUso.InterfacesCasosUso.ICUCategoria;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        public ICUListadoCategoria CUListadoCategoria { get; set; }

        public CategoriaController(ICUListadoCategoria cuListadoCategoria)
        {
            CUListadoCategoria = cuListadoCategoria;
        }

        // GET api/Categoria
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(CUListadoCategoria.Ejecutar());
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }
    }
}
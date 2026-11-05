using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class HistoriaController : ControllerBase
    {
        public ICUListadoHistoria CUListadoHistoria { get; set; }

        public ICUBuscarHistoria CUBuscarHistoria { get; set; }
        public ICUListadoHistoriaPublicada CUListadoHistoriaPublicada { get; set; }

        public HistoriaController(ICUListadoHistoria cuListadoHistoria, ICUBuscarHistoria cuBuscarHistoria, ICUListadoHistoriaPublicada cuListadoHistoriaPublicada)
        {
            CUListadoHistoria = cuListadoHistoria;
            CUBuscarHistoria = cuBuscarHistoria;
            CUListadoHistoriaPublicada = cuListadoHistoriaPublicada;
        }

        [HttpGet("{id}", Name = "GetHistoria")]
        public IActionResult Get(int id)
        {
            try
            {
                if (id > 0)
                {
                    return Ok(CUBuscarHistoria.Ejecutar(id));
                }

                return BadRequest("El id no es correcto");
            }
            catch (HistoriaInvalidaException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(CUListadoHistoria.Ejecutar());
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }

        [HttpGet("Publicadas")]
        public IActionResult GetPublicadas(int idCategoria = 0)
        {
            try
            {
                return Ok(CUListadoHistoriaPublicada.Ejecutar(idCategoria));
            }
            catch (HistoriaInvalidaException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }
    }
}
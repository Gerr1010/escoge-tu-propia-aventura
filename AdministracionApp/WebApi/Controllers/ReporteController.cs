using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Authorize(Roles = "Administrador")]
    [Route("api/[controller]")]
    [ApiController]
    public class ReporteController : ControllerBase
    {
        public ICUListadoFinalesHistoria CUListadoFinalesHistoria { get; set; }
        public ICURankingUsuario CURankingUsuario { get; set; }
        public ICURankingHistoria CURankingHistoria { get; set; }

        public ReporteController(ICUListadoFinalesHistoria cuListadoFinalesHistoria,
            ICURankingUsuario cuRankingUsuario, ICURankingHistoria cuRankingHistoria)
        {
            CUListadoFinalesHistoria = cuListadoFinalesHistoria;
            CURankingUsuario = cuRankingUsuario;
            CURankingHistoria = cuRankingHistoria;
        }

        // GET api/Reporte/FinalesHistoria/5
        [HttpGet("FinalesHistoria/{idHistoria}")]
        public IActionResult GetFinalesHistoria(int idHistoria)
        {
            try
            {
                if (idHistoria > 0)
                {
                    return Ok(CUListadoFinalesHistoria.Ejecutar(idHistoria));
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

        // GET api/Reporte/UsuariosMasLeidos
        [HttpGet("UsuariosMasLeidos")]
        public IActionResult GetUsuariosMasLeidos()
        {
            try
            {
                return Ok(CURankingUsuario.Ejecutar());
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }

        // GET api/Reporte/HistoriasMasLeidas
        [HttpGet("HistoriasMasLeidas")]
        public IActionResult GetHistoriasMasLeidas()
        {
            try
            {
                return Ok(CURankingHistoria.Ejecutar());
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }
    }
}
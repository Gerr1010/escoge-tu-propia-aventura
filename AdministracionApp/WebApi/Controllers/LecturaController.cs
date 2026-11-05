using CasosDeUso.DTOs.DTOLectura;
using CasosDeUso.InterfacesCasosUso.ICULectura;
using Excepciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Authorize(Roles = "Lector")]
    [Route("api/[controller]")]
    [ApiController]
    public class LecturaController : ControllerBase
    {
        public ICUIniciarLectura CUIniciarLectura { get; set; }
        public ICUAvanzarLectura CUAvanzarLectura { get; set; }
        public ICUBuscarLectura CUBuscarLectura { get; set; }
        public ICUHistorialLecturas CUHistorialLecturas { get; set; }

        public LecturaController(ICUIniciarLectura cuIniciarLectura,
            ICUAvanzarLectura cuAvanzarLectura, ICUBuscarLectura cuBuscarLectura, 
            ICUHistorialLecturas cuHistorialLecturas)
        {
            CUIniciarLectura = cuIniciarLectura;
            CUAvanzarLectura = cuAvanzarLectura;
            CUBuscarLectura = cuBuscarLectura;
            CUHistorialLecturas = cuHistorialLecturas;
        }

        [HttpGet("{id:int}", Name = "GetLectura")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(CUBuscarLectura.Ejecutar(User.Identity.Name, id));
            }
            catch (LecturaInvalidaException ex)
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

        [HttpPost]
        public IActionResult Post([FromBody] DTOIniciarLectura dtoIniciar)
        {
            try
            {
                DTOCapituloLectura capitulo = CUIniciarLectura.Ejecutar(User.Identity.Name, dtoIniciar.HistoriaId);
                return CreatedAtRoute("GetLectura", new { id = capitulo.LecturaId }, capitulo);
            }
            catch (HistoriaInvalidaException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }

        [HttpPost("{id}/Avanzar")]
        public IActionResult PostAvanzar(int id, [FromBody] DTOAvanzarLectura dtoAvanzar)
        {
            try
            {
                return Ok(CUAvanzarLectura.Ejecutar(User.Identity.Name, id, dtoAvanzar.OpcionId));
            }
            catch (LecturaInvalidaException ex)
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

        [HttpGet("Historial")]
        public IActionResult GetHistorial(int mes, int anio)
        {
            try
            {
                return Ok(CUHistorialLecturas.Ejecutar(User.Identity.Name, mes, anio));
            }
            catch (LecturaInvalidaException ex)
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
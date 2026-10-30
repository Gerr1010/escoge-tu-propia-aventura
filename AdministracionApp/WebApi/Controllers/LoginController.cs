using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Token;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        public ICULoginUsuario CULoginUsuario { get; set; }

        public LoginController(ICULoginUsuario cuLoginUsuario)
        {
            CULoginUsuario = cuLoginUsuario;
        }

        // POST api/Login
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Post([FromBody] DTOLogin dtoLogin)
        {
            try
            {
                DTOUsuarioLogueado dtoUsuario = CULoginUsuario.Ejecutar(dtoLogin);
                dtoUsuario.Token = ManejadorToken.CrearToken(dtoUsuario);
                return Ok(dtoUsuario);
            }
            catch (UsuarioInvalidoException ex)
            {
                return Unauthorized(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error");
            }
        }
    }
}
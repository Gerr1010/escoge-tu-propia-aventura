using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    public class UsuarioController : Controller
    {
        private ICUAltaUsuario CUAltaUsuario { get; set; }

        public UsuarioController(ICUAltaUsuario cuAltaUsuario)
        {
            CUAltaUsuario = cuAltaUsuario;
        }

        // GET: UsuarioController
        public ActionResult Index()
        {
            return View();
        }

        // GET: UsuarioController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOUsuario dtoUsuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CUAltaUsuario.Ejecutar(dtoUsuario);
                }
                else
                {
                    throw new UsuarioInvalidoException("Los datos no son correctos");
                }
            }
            catch (UsuarioInvalidoException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (EmailInvalidoException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (PasswordInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View();
        }
    }
}
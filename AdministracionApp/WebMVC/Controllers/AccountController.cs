using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    public class AccountController : Controller
    {
        private ICULogin CULogin { get; set; }

        public AccountController(ICULogin cuLogin)
        {
            CULogin = cuLogin;
        }

        // GET: AccountController/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: AccountController/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(DTOLogin dtoLogin)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    Usuario usuario = CULogin.Ejecutar(dtoLogin);

                    HttpContext.Session.SetString("id", usuario.Id.ToString());
                    HttpContext.Session.SetString("nombreUsuario", usuario.NombreUsuario);
                    HttpContext.Session.SetString("rol", usuario.Rol.ToString());

                    return RedirectToAction("Index", "Home");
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
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(dtoLogin);
        }

        // GET: AccountController/Logout
        public ActionResult ConfirmarLogout()
        {
            return View();
        }

        // POST: AccountController/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogoutConfirmado()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
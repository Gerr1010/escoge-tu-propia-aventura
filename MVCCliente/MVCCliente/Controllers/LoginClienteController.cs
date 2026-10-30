using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DTOUsuario;
using MVCCliente.Models.DTOs.DTOUsuario;
using Newtonsoft.Json;

namespace MVCCliente.Controllers
{
    public class LoginClienteController : Controller
    {
        public string URLBase;

        public LoginClienteController(IConfiguration configuration)
        {
            URLBase = configuration.GetValue<string>("URLBase");
            URLBase += "Login";
        }

        // GET: LoginClienteController/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: LoginClienteController/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(DTOLogin dtoLogin)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    HttpClient client = new HttpClient();
                    HttpResponseMessage respuesta = client.PostAsJsonAsync(URLBase, dtoLogin).Result;
                    if (respuesta.IsSuccessStatusCode)
                    {
                        string datos = respuesta.Content.ReadAsStringAsync().Result;
                        DTOUsuarioLogueado dtoLogueado = JsonConvert.DeserializeObject<DTOUsuarioLogueado>(datos);

                        HttpContext.Session.SetString("token", dtoLogueado.Token);
                        HttpContext.Session.SetString("nombreUsuario", dtoLogueado.NombreUsuario);
                        HttpContext.Session.SetString("rol", dtoLogueado.Rol);

                        return RedirectToAction("Index", "HistoriaCliente");
                    }
                    else
                    {
                        ViewBag.Mensaje = respuesta.Content.ReadAsStringAsync().Result;
                    }
                }
                else
                {
                    ViewBag.Mensaje = "Los datos no son correctos";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(dtoLogin);
        }

        // POST: LoginClienteController/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
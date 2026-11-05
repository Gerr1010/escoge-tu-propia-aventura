using Microsoft.AspNetCore.Mvc;

namespace MVCCliente.Controllers
{
    public class EstiloController : Controller
    {
        // POST: Estilo/Cambiar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cambiar(string estilo, string urlAnterior)
        {
            if (estilo == "claro" || estilo == "oscuro")
            {
                HttpContext.Session.SetString("estilo", estilo);
            }

            if (!string.IsNullOrEmpty(urlAnterior) && Url.IsLocalUrl(urlAnterior))
            {
                return Redirect(urlAnterior);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    public class EstiloController : Controller
    {
        // POST: EstiloController/Cambiar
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
            return RedirectToAction("Index", "Historia");
        }
    }
}
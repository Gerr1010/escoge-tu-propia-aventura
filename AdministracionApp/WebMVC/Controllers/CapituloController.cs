using CasosDeUso.DTOs.DTOCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using Excepciones;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Filtros;

namespace WebMVC.Controllers
{
    [SoloAdministrador]
    public class CapituloController : Controller
    {
        private ICUAltaCapitulo CUAltaCapitulo { get; set; }
        private ICUListadoIntermedio CUListadoIntermedio { get; set; }

        public CapituloController(ICUAltaCapitulo cuAltaCapitulo, ICUListadoIntermedio cuListadoIntermedio)
        {
            CUAltaCapitulo = cuAltaCapitulo;
            CUListadoIntermedio = cuListadoIntermedio;
        }

        public ActionResult Create(bool exito = false)
        {
            if (exito)
            {
                ViewBag.Exito = "El capítulo se creó correctamente";
            }

            CargarListaAntecedentes();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOCapitulo dtoCapitulo)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CUAltaCapitulo.Ejecutar(dtoCapitulo, HttpContext.Session.GetString("nombreUsuario"));
                    return RedirectToAction(nameof(Create), new { exito = true });
                }
                else
                {
                    throw new CapituloInvalidoException("Los datos no son correctos");
                }
            }
            catch (CapituloInvalidoException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (OpcionInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }

            CargarListaAntecedentes();
            return View();
        }

        private void CargarListaAntecedentes()
        {
            ViewBag.Capitulos = CUListadoIntermedio.Ejecutar();
        }
    }
}
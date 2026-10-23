using CasosDeUso.DTOs.DTOCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using Excepciones;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    public class CapituloController : Controller
    {
        private ICUAltaCapitulo CUAltaCapitulo { get; set; }
        private ICUListadoIntermedio CUListadoIntermedio { get; set; }

        public CapituloController(ICUAltaCapitulo cuAltaCapitulo, ICUListadoIntermedio cuListadoIntermedio)
        {
            CUAltaCapitulo = cuAltaCapitulo;
            CUListadoIntermedio = cuListadoIntermedio;
        }

        // GET: CapituloController/Create
        public ActionResult Create()
        {
            CargarListaAntecedentes();
            return View();
        }

        // POST: CapituloController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOCapitulo dtoCapitulo)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CUAltaCapitulo.Ejecutar(dtoCapitulo);
                    ModelState.Clear();
                    ViewBag.Exito = "El capítulo se creó correctamente";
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
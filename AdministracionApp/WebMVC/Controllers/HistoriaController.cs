using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUCategoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Filtros;

namespace WebMVC.Controllers
{
    [SoloAdministrador]
    public class HistoriaController : Controller
    {
        private ICUAltaHistoria CUAltaHistoria { get; set; }
        private ICUListadoHistoria CUListadoHistoria { get; set; }
        private ICUBuscarHistoria CUBuscarHistoria { get; set; }
        private ICUListadoCategoria CUListadoCategoria { get; set; }
        private ICUEliminarHistoria CUEliminarHistoria { get; set; }
        private ICUModificarHistoria CUModificarHistoria { get; set; }

        public HistoriaController(ICUAltaHistoria cuAltaHistoria, ICUListadoHistoria cuListadoHistoria,
            ICUBuscarHistoria cuBuscarHistoria, ICUListadoCategoria cuListadoCategoria, 
            ICUEliminarHistoria cuEliminarHistoria, ICUModificarHistoria cuModificarHistoria)
        {
            CUAltaHistoria = cuAltaHistoria;
            CUListadoHistoria = cuListadoHistoria;
            CUBuscarHistoria = cuBuscarHistoria;
            CUListadoCategoria = cuListadoCategoria;
            CUEliminarHistoria = cuEliminarHistoria;
            CUModificarHistoria = cuModificarHistoria;
        }

        public ActionResult Index()
        {
            IEnumerable<DTOListadoHistoria> historias = new List<DTOListadoHistoria>();
            try
            {
                historias = CUListadoHistoria.Ejecutar();
            }
            catch
            {
                ViewBag.Mensaje = "Error";
            }
            return View(historias);
        }

        public ActionResult Details(int id)
        {
            DTOHistoriaDetalle dtoHistoria = new DTOHistoriaDetalle();
            try
            {
                if (id <= 0)
                {
                    throw new HistoriaInvalidaException("El id no es correcto");
                }
                dtoHistoria = CUBuscarHistoria.Ejecutar(id);
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (NotFoundException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(dtoHistoria);
        }

        public ActionResult Create()
        {
            CargarListasDelFormulario();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOHistoria dtoHistoria)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CUAltaHistoria.Ejecutar(dtoHistoria, HttpContext.Session.GetString("nombreUsuario"));
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    throw new HistoriaInvalidaException("Los datos no son correctos");
                }
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }

            CargarListasDelFormulario();
            return View();
        }

        private void CargarListasDelFormulario()
        {
            ViewBag.Categorias = CUListadoCategoria.Ejecutar();
        }

        public ActionResult Delete(int id)
        {
            DTOHistoriaDetalle dtoHistoria = new DTOHistoriaDetalle();
            try
            {
                if (id <= 0)
                {
                    throw new HistoriaInvalidaException("El id no es correcto");
                }
                dtoHistoria = CUBuscarHistoria.Ejecutar(id);
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (NotFoundException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(dtoHistoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, DTOHistoriaDetalle dtoHistoria)
        {
            try
            {
                if (id <= 0)
                {
                    throw new HistoriaInvalidaException("El id no es correcto");
                }

                if (id != dtoHistoria.Id)
                {
                    throw new HistoriaInvalidaException("Los ids no coinciden");
                }
                CUEliminarHistoria.Ejecutar(id);

                return RedirectToAction(nameof(Index));
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (NotFoundException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (ConflictException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }

            return View(dtoHistoria);
        }

        public ActionResult Edit(int id)
        {
            DTOHistoriaDetalle dtoHistoria = new DTOHistoriaDetalle();
            try
            {
                if (id <= 0)
                {
                    throw new HistoriaInvalidaException("El id no es correcto");
                }
                dtoHistoria = CUBuscarHistoria.Ejecutar(id);
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (NotFoundException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }

            CargarListasDelFormulario();
            return View(dtoHistoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, DTOHistoriaDetalle dtoHistoria)
        {
            try
            {
                if (id <= 0)
                {
                    throw new HistoriaInvalidaException("El id no es correcto");
                }

                if (id != dtoHistoria.Id)
                {
                    throw new HistoriaInvalidaException("Los ids no coinciden");
                }

                if (ModelState.IsValid)
                {
                    CUModificarHistoria.Ejecutar(dtoHistoria, HttpContext.Session.GetString("nombreUsuario"));
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    throw new HistoriaInvalidaException("Los datos no son correctos");
                }
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (NotFoundException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (ConflictException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }

            CargarListasDelFormulario();
            return View(dtoHistoria);
        }
    }
}
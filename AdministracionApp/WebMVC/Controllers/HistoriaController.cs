using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCategoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaNegocio.InterfacesRepositorio;
using LogicaAplicacion.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    public class HistoriaController : Controller
    {
        private ICUAltaHistoria CUAltaHistoria { get; set; }
        private ICUListadoHistoria CUListadoHistoria { get; set; }
        private ICUDetalleHistoria CUDetalleHistoria { get; set; }
        private ICUListadoCategoria CUListadoCategoria { get; set; }
        private ICUListadoIntermedio CUListadoIntermedio { get; set; }
        private IRepositorioCapitulo RepoCapitulo { get; set; }

        public HistoriaController(ICUAltaHistoria cuAltaHistoria, ICUListadoHistoria cuListadoHistoria, ICUDetalleHistoria cuDetalleHistoria, ICUListadoCategoria cuListadoCategoria, ICUListadoIntermedio cuListadoIntermedio, IRepositorioCapitulo repoCapitulo)
        {
            CUAltaHistoria = cuAltaHistoria;
            CUListadoHistoria = cuListadoHistoria;
            CUDetalleHistoria = cuDetalleHistoria;
            CUListadoCategoria = cuListadoCategoria;
            CUListadoIntermedio = cuListadoIntermedio;
            RepoCapitulo = repoCapitulo;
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
                dtoHistoria = CUDetalleHistoria.Ejecutar(id);
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(dtoHistoria);
        }

        // GET: HistoriaController/Create
        public ActionResult Create()
        {
            CargarListasDelFormulario();
            return View();
        }

        // POST: HistoriaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DTOHistoria dtoHistoria)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CUAltaHistoria.Ejecutar(dtoHistoria);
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
            ViewBag.Capitulos = CUListadoIntermedio.Ejecutar();
        }
    }
}
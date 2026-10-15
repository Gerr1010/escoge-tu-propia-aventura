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

        // GET: HistoriaController
        public ActionResult Index()
        {
            IEnumerable<DTOListadoHistoria> historias = CUListadoHistoria.Ejecutar();
            return View(historias);
        }

        // GET: HistoriaController/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                DTOHistoriaDetalle historia = CUDetalleHistoria.Ejecutar(id);
                return View(historia);
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View();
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
                CUAltaHistoria.Ejecutar(dtoHistoria);
                return RedirectToAction(nameof(Index));
            }
            catch (HistoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = ex.Message;
            }

            CargarListasDelFormulario();
            return View();
        }

        private void CargarListasDelFormulario()
        {
            ViewBag.Categorias = CUListadoCategoria.Ejecutar();
            ViewBag.Capitulos = MapperCapitulo.ListadoIntermedioToListadoDTOCapitulo(RepoCapitulo.FindAllIntermedios());
        }
    }
}
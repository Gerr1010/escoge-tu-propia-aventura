using CasosDeUso.DTOs.DTOCapitulo;
using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    //Esto deberia ir en el mvc cliente pero ya lo habia hecho en el mvc administrador,
    //te lo comente por mail y me dijiste que lo deje asi, haciendote acordar de eso con este comentario.
    public class ReporteController : Controller
    {
        private ICUListadoHistoria CUListadoHistoria { get; set; }
        private ICUListadoFinalesHistoria CUListadoFinalesHistoria { get; set; }
        private ICURankingUsuario CURankingUsuario { get; set; }
        private ICURankingHistoria CURankingHistoria { get; set; }

        public ReporteController(ICUListadoHistoria cuListadoHistoria, ICUListadoFinalesHistoria cuListadoFinalesHistoria,
            ICURankingUsuario cuRankingUsuario, ICURankingHistoria cuRankingHistoria)
        {
            CUListadoHistoria = cuListadoHistoria;
            CUListadoFinalesHistoria = cuListadoFinalesHistoria;
            CURankingUsuario = cuRankingUsuario;
            CURankingHistoria = cuRankingHistoria;
        }

        // GET: Reporte/HistoriasMasLeidas
        public ActionResult HistoriasMasLeidas()
        {
            IEnumerable<DTORankingHistoria> ranking = new List<DTORankingHistoria>();
            try
            {
                ranking = CURankingHistoria.Ejecutar();
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(ranking);
        }

        // GET: Reporte/UsuariosMasLeidos
        public ActionResult UsuariosMasLeidos()
        {
            IEnumerable<DTORankingUsuario> ranking = new List<DTORankingUsuario>();
            try
            {
                ranking = CURankingUsuario.Ejecutar();
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(ranking);
        }

        // GET: Reporte/FinalMasAlcanzado?idHistoria=3
        public ActionResult FinalMasAlcanzado(int idHistoria)
        {
            IEnumerable<DTOListadoFinal> finales = new List<DTOListadoFinal>();
            try
            {
                ViewBag.Historias = CUListadoHistoria.Ejecutar();
                ViewBag.IdHistoria = idHistoria;

                if (idHistoria > 0)
                {
                    finales = CUListadoFinalesHistoria.Ejecutar(idHistoria);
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
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }

            return View(finales);
        }
    }
}
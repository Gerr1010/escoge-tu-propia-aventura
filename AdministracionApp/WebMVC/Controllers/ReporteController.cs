using CasosDeUso.DTOs.DTOCapitulo;
using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Filtros;

namespace WebMVC.Controllers
{
    //Los reportes debian ir solo en WebApi y MVCCliente, pero ya lo había implementado acá y te lo dije por mail
    //me dijiste que te hiciera acordar con un comentario.
    [SoloAdministrador]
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
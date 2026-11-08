using CasosDeUso.DTOs.DTOAuditoria;
using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUAuditoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Filtros;

namespace WebMVC.Controllers
{
    [SoloAdministrador]
    public class AuditoriaController : Controller
    {
        private ICUListadoAuditoria CUListadoAuditoria { get; set; }
        private ICUListadoHistoria CUListadoHistoria { get; set; }
        private ICUListadoAdministrador CUListadoAdministrador { get; set; }

        public AuditoriaController(ICUListadoAuditoria cuListadoAuditoria,
            ICUListadoHistoria cuListadoHistoria, ICUListadoAdministrador cuListadoAdministrador)
        {
            CUListadoAuditoria = cuListadoAuditoria;
            CUListadoHistoria = cuListadoHistoria;
            CUListadoAdministrador = cuListadoAdministrador;
        }

        public ActionResult Index(int idHistoria, int idAdministrador)
        {
            IEnumerable<DTOListadoAuditoria> auditorias = new List<DTOListadoAuditoria>();
            ViewBag.IdHistoria = idHistoria;
            ViewBag.IdAdministrador = idAdministrador;
            ViewBag.Historias = new List<DTOListadoHistoria>();
            ViewBag.Administradores = new List<DTOListadoUsuario>();
            try
            {
                ViewBag.Historias = CUListadoHistoria.Ejecutar();
                ViewBag.Administradores = CUListadoAdministrador.Ejecutar();
                auditorias = CUListadoAuditoria.Ejecutar(idHistoria, idAdministrador);
            }
            catch (AuditoriaInvalidaException ex)
            {
                ViewBag.Mensaje = ex.Message;
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(auditorias);
        }
    }
}
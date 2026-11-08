using System;

namespace CasosDeUso.DTOs.DTOAuditoria
{
    public class DTOListadoAuditoria
    {
        public int Id { get; set; }
        public string Accion { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreAdministrador { get; set; }
        public string TituloHistoria { get; set; }
    }
}
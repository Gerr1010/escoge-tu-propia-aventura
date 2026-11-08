using CasosDeUso.DTOs.DTOAuditoria;
using LogicaNegocio.EntidadesNegocio;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.Mappers
{
    public class MapperAuditoria
    {
        public static IEnumerable<DTOListadoAuditoria> ListadoAuditoriaToListadoDTOAuditoria(IEnumerable<Auditoria> auditorias)
        {
            return auditorias.Select(a => new DTOListadoAuditoria
            {
                Id = a.Id,
                Accion = a.Accion,
                Fecha = a.Fecha,
                NombreAdministrador = a.Administrador.NombreUsuario,
                TituloHistoria = a.Historia != null ? a.Historia.Titulo : null
            });
        }
    }
}
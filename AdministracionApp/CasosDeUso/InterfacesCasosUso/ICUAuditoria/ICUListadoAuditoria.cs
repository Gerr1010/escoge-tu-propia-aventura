using CasosDeUso.DTOs.DTOAuditoria;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUAuditoria
{
    public interface ICUListadoAuditoria
    {
        IEnumerable<DTOListadoAuditoria> Ejecutar(int idHistoria, int idAdministrador);
    }
}
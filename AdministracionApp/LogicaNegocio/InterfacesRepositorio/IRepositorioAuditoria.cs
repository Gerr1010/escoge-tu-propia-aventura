using LogicaNegocio.EntidadesNegocio;
using System.Collections.Generic;

namespace LogicaNegocio.InterfacesRepositorio
{
    public interface IRepositorioAuditoria : IRepository<Auditoria>
    {
        IEnumerable<Auditoria> FindFiltradas(int idHistoria, int idAdministrador);
    }
}
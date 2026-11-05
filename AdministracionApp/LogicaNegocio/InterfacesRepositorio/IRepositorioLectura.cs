using LogicaNegocio.EntidadesNegocio;
using System.Collections.Generic;

namespace LogicaNegocio.InterfacesRepositorio
{
    public interface IRepositorioLectura : IRepository<Lectura>
    {
        IEnumerable<Lectura> FindCompletadas();
        IEnumerable<Lectura> FindPorUsuarioYMes(string nombreUsuario, int mes, int anio);
    }
}

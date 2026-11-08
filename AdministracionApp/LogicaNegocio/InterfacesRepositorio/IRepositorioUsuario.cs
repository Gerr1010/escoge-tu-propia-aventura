using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorio
{
    public interface IRepositorioUsuario : IRepository<Usuario>
    {
        Usuario ObtenerPorNombreUsuario(string nombreUsuario);
        IEnumerable<Usuario> FindAdministradores();
    }
}

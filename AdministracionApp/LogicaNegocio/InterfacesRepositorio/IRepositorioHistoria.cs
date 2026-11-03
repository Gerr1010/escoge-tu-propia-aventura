using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorio
{
    public interface IRepositorioHistoria : IRepository<Historia>
    {
        IEnumerable<Final> FindFinales(int idHistoria);
        IEnumerable<Historia> FindPublicadas(int idCategoria);
    }
}

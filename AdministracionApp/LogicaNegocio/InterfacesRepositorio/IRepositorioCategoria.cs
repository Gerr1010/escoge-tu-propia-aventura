using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorio
{
    public interface IRepositorioCategoria : IRepository<Categoria>
    {
        List<Categoria> ObtenerPorIds(List<int> ids);
    }
}

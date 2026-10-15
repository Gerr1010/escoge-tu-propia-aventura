using CasosDeUso.DTOs.DTOCategoria;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUCategoria
{
    public interface ICUListadoCategoria
    {
        IEnumerable<DTOListadoCategoria> Ejecutar();
    }
}
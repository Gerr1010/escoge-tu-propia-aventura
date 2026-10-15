using CasosDeUso.DTOs.DTOCapitulo;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUCapitulo
{
    public interface ICUListadoIntermedio
    {
        IEnumerable<DTOListadoCapitulo> Ejecutar();
    }
}
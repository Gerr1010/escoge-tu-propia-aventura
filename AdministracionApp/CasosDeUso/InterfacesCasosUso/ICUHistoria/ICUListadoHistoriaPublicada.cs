using CasosDeUso.DTOs.DTOHistoria;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUHistoria
{
    public interface ICUListadoHistoriaPublicada
    {
        IEnumerable<DTOListadoHistoria> Ejecutar(int idCategoria);
    }
}
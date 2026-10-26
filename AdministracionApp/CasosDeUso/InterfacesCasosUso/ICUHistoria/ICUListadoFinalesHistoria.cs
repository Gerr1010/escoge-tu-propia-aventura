using CasosDeUso.DTOs.DTOCapitulo;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUHistoria
{
    public interface ICUListadoFinalesHistoria
    {
        IEnumerable<DTOListadoFinal> Ejecutar(int idHistoria);
    }
}
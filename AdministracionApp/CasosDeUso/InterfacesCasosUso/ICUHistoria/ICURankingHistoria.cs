using CasosDeUso.DTOs.DTOHistoria;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUHistoria
{
    public interface ICURankingHistoria
    {
        IEnumerable<DTORankingHistoria> Ejecutar();
    }
}
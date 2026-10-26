using CasosDeUso.DTOs.DTOUsuario;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUUsuario
{
    public interface ICURankingUsuario
    {
        IEnumerable<DTORankingUsuario> Ejecutar();
    }
}
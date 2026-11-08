using CasosDeUso.DTOs.DTOUsuario;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICUUsuario
{
    public interface ICUListadoAdministrador
    {
        IEnumerable<DTOListadoUsuario> Ejecutar();
    }
}
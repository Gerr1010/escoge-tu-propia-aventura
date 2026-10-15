using CasosDeUso.DTOs.DTOUsuario;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosUso.ICUUsuario
{
    public interface ICUAltaUsuario
    {
        void Ejecutar(DTOUsuario dtoUsuario);
    }
}
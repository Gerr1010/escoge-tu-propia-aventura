using CasosDeUso.DTOs.DTOUsuario;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Text;

namespace CasosDeUso.InterfacesCasosUso.ICUUsuario
{
    public interface ICULogin
    {
        Usuario Ejecutar(DTOLogin dtoLogin);
    }
}

using CasosDeUso.DTOs.DTOUsuario;

namespace CasosDeUso.InterfacesCasosUso.ICUUsuario
{
    public interface ICULoginUsuario
    {
        DTOUsuarioLogueado Ejecutar(DTOLogin dtoLogin);
    }
}
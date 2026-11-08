using CasosDeUso.DTOs.DTOHistoria;

namespace CasosDeUso.InterfacesCasosUso.ICUHistoria
{
    public interface ICUAltaHistoria
    {
        void Ejecutar(DTOHistoria dtoHistoria, string nombreAdministrador);
    }
}
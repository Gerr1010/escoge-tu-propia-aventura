using CasosDeUso.DTOs.DTOHistoria;

namespace CasosDeUso.InterfacesCasosUso.ICUHistoria
{
    public interface ICUModificarHistoria
    {
        void Ejecutar(DTOHistoriaDetalle dtoHistoria, string nombreAdministrador);
    }
}
using CasosDeUso.DTOs.DTOHistoria;

namespace CasosDeUso.InterfacesCasosUso.ICUHistoria
{
    public interface ICUBuscarHistoria
    {
        DTOHistoriaDetalle Ejecutar(int id);
    }
}
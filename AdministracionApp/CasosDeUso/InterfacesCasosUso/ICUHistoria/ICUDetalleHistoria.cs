using CasosDeUso.DTOs.DTOHistoria;

namespace CasosDeUso.InterfacesCasosUso.ICUHistoria
{
    public interface ICUDetalleHistoria
    {
        DTOHistoriaDetalle Ejecutar(int id);
    }
}
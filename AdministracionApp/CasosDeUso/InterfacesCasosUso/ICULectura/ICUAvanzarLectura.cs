using CasosDeUso.DTOs.DTOLectura;

namespace CasosDeUso.InterfacesCasosUso.ICULectura
{
    public interface ICUAvanzarLectura
    {
        DTOCapituloLectura Ejecutar(string nombreUsuario, int idLectura, int idOpcion);
    }
}
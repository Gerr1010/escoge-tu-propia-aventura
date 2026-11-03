using CasosDeUso.DTOs.DTOLectura;

namespace CasosDeUso.InterfacesCasosUso.ICULectura
{
    public interface ICUBuscarLectura
    {
        DTOCapituloLectura Ejecutar(string nombreUsuario, int idLectura);
    }
}
using CasosDeUso.DTOs.DTOLectura;

namespace CasosDeUso.InterfacesCasosUso.ICULectura
{
    public interface ICUIniciarLectura
    {
        DTOCapituloLectura Ejecutar(string nombreUsuario, int idHistoria);
    }
}
using CasosDeUso.DTOs.DTOCapitulo;

namespace CasosDeUso.InterfacesCasosUso.ICUCapitulo
{
    public interface ICUAltaCapitulo
    {
        void Ejecutar(DTOCapitulo dtoCapitulo, string nombreAdministrador);
    }
}
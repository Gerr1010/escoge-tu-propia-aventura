using CasosDeUso.DTOs.DTOLectura;
using System.Collections.Generic;

namespace CasosDeUso.InterfacesCasosUso.ICULectura
{
    public interface ICUHistorialLecturas
    {
        IEnumerable<DTOHistorialLectura> Ejecutar(string nombreUsuario, int mes, int anio);
    }
}
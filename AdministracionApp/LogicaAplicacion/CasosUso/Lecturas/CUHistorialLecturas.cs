using CasosDeUso.DTOs.DTOLectura;
using CasosDeUso.InterfacesCasosUso.ICULectura;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Lecturas
{
    public class CUHistorialLecturas : ICUHistorialLecturas
    {
        public IRepositorioLectura RepoLectura { get; set; }

        public CUHistorialLecturas(IRepositorioLectura repoLectura)
        {
            RepoLectura = repoLectura;
        }

        public IEnumerable<DTOHistorialLectura> Ejecutar(string nombreUsuario, int mes, int anio)
        {
            if (mes < 1 || mes > 12)
            {
                throw new LecturaInvalidaException("El mes tiene que estar entre 1 y 12");
            }

            if (anio < 1)
            {
                throw new LecturaInvalidaException("El año no es correcto");
            }

            IEnumerable<Lectura> lecturas = RepoLectura.FindPorUsuarioYMes(nombreUsuario, mes, anio);

            return MapperLectura.ListadoLecturaToListadoDTOHistorial(lecturas);
        }
    }
}
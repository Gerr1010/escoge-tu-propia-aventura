using CasosDeUso.DTOs.DTOCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Capitulos
{
    public class CUListadoIntermedio : ICUListadoIntermedio
    {
        public IRepositorioCapitulo RepoCapitulo { get; set; }

        public CUListadoIntermedio(IRepositorioCapitulo repoCapitulo)
        {
            RepoCapitulo = repoCapitulo;
        }

        public IEnumerable<DTOListadoCapitulo> Ejecutar()
        {
            IEnumerable<Intermedio> intermedios = RepoCapitulo.FindAllIntermedios();

            return MapperCapitulo.ListadoIntermedioToListadoDTOCapitulo(intermedios);
        }
    }
}
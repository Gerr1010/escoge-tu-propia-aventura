using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUListadoHistoria : ICUListadoHistoria
    {
        public IRepositorioHistoria RepoHistoria { get; set; }

        public CUListadoHistoria(IRepositorioHistoria repoHistoria)
        {
            RepoHistoria = repoHistoria;
        }

        public IEnumerable<DTOListadoHistoria> Ejecutar()
        {
            IEnumerable<Historia> historias = RepoHistoria.FindAll();

            return MapperHistoria.ListadoHistoriaToListadoDTOHistoria(historias);
        }
    }
}
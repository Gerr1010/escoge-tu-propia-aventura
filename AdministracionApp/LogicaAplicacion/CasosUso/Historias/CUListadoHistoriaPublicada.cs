using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUListadoHistoriaPublicada : ICUListadoHistoriaPublicada
    {
        public IRepositorioHistoria RepoHistoria { get; set; }

        public CUListadoHistoriaPublicada(IRepositorioHistoria repoHistoria)
        {
            RepoHistoria = repoHistoria;
        }

        public IEnumerable<DTOListadoHistoria> Ejecutar(int idCategoria)
        {
            if (idCategoria < 0)
            {
                throw new HistoriaInvalidaException("El id de la categoría no es correcto");
            }

            IEnumerable<Historia> historias = RepoHistoria.FindPublicadas(idCategoria);

            return MapperHistoria.ListadoHistoriaToListadoDTOHistoria(historias);
        }
    }
}
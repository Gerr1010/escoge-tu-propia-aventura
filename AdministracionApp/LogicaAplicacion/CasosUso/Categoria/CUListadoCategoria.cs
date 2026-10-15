using CasosDeUso.DTOs.DTOCategoria;
using CasosDeUso.InterfacesCasosUso.ICUCategoria;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Categorias
{
    public class CUListadoCategoria : ICUListadoCategoria
    {
        public IRepositorioCategoria RepoCategoria { get; set; }

        public CUListadoCategoria(IRepositorioCategoria repoCategoria)
        {
            RepoCategoria = repoCategoria;
        }

        public IEnumerable<DTOListadoCategoria> Ejecutar()
        {
            IEnumerable<Categoria> categorias = RepoCategoria.FindAll();

            return MapperCategoria.ListadoCategoriaToListadoDTOCategoria(categorias);
        }
    }
}
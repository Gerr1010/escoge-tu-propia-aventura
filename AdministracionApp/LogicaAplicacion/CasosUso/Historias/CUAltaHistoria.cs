using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUAltaHistoria : ICUAltaHistoria
    {
        public IRepositorioHistoria RepoHistoria { get; set; }
        public IRepositorioCategoria RepoCategoria { get; set; }

        public CUAltaHistoria(IRepositorioHistoria repoHistoria, IRepositorioCategoria repoCategoria)
        {
            RepoHistoria = repoHistoria;
            RepoCategoria = repoCategoria;
        }

        public int Ejecutar(DTOHistoria dtoHistoria)
        {
            if (dtoHistoria == null)
            {
                throw new HistoriaInvalidaException("Datos incorrectos");
            }

            if (dtoHistoria.CategoriasIds == null)
            {
                throw new HistoriaInvalidaException("Debe seleccionar al menos una categoría");
            }

            List<Categoria> categorias = RepoCategoria.ObtenerPorIds(dtoHistoria.CategoriasIds);
            Historia historia = MapperHistoria.DTOHistoriaToHistoria(dtoHistoria, categorias);
            RepoHistoria.Add(historia);
            return historia.Id;
        }
    }
}
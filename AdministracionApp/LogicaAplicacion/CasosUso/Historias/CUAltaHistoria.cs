using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUAltaHistoria : ICUAltaHistoria
    {
        private IRepositorioHistoria RepoHistoria { get; set; }
        private IRepositorioCategoria RepoCategoria { get; set; }
        private IRepositorioCapitulo RepoCapitulo { get; set; }

        public CUAltaHistoria(IRepositorioHistoria repoHistoria, IRepositorioCategoria repoCategoria, IRepositorioCapitulo repoCapitulo)
        {
            RepoHistoria = repoHistoria;
            RepoCategoria = repoCategoria;
            RepoCapitulo = repoCapitulo;
        }

        public void Ejecutar(DTOHistoria dtoHistoria)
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

            Intermedio capituloInicial = RepoCapitulo.FindIntermedioById(dtoHistoria.CapituloInicialId);
            if (capituloInicial == null)
            {
                throw new HistoriaInvalidaException("El capítulo inicial indicado no existe");
            }

            Historia historia = Mappers.MapperHistoria.DTOHistoriaToHistoria(dtoHistoria, categorias, capituloInicial);
            RepoHistoria.Add(historia);
        }
    }
}
using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUModificarHistoria : ICUModificarHistoria
    {
        public IRepositorioHistoria RepoHistoria { get; set; }
        public IRepositorioCategoria RepoCategoria { get; set; }
        public IRepositorioCapitulo RepoCapitulo { get; set; }

        public CUModificarHistoria(IRepositorioHistoria repoHistoria, IRepositorioCategoria repoCategoria, IRepositorioCapitulo repoCapitulo)
        {
            RepoHistoria = repoHistoria;
            RepoCategoria = repoCategoria;
            RepoCapitulo = repoCapitulo;
        }

        public void Ejecutar(DTOHistoriaDetalle dtoHistoria)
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
                throw new HistoriaInvalidaException("El capítulo inicial indicado no existe o no es de tipo intermedio");
            }

            Historia historiaNueva = MapperHistoria.DTOHistoriaDetalleToHistoria(dtoHistoria, categorias, capituloInicial);
            RepoHistoria.Update(dtoHistoria.Id, historiaNueva);
        }
    }
}
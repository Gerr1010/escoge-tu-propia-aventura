using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUModificarHistoria : ICUModificarHistoria
    {
        public IRepositorioHistoria RepoHistoria { get; set; }
        public IRepositorioCategoria RepoCategoria { get; set; }
        public IRepositorioUsuario RepoUsuario { get; set; }
        public IRepositorioAuditoria RepoAuditoria { get; set; }

        public CUModificarHistoria(IRepositorioHistoria repoHistoria, IRepositorioCategoria repoCategoria,
            IRepositorioUsuario repoUsuario, IRepositorioAuditoria repoAuditoria)
        {
            RepoHistoria = repoHistoria;
            RepoCategoria = repoCategoria;
            RepoUsuario = repoUsuario;
            RepoAuditoria = repoAuditoria;
        }

        public void Ejecutar(DTOHistoriaDetalle dtoHistoria, string nombreAdministrador)
        {
            if (dtoHistoria == null)
            {
                throw new HistoriaInvalidaException("Datos incorrectos");
            }

            if (dtoHistoria.CategoriasIds == null)
            {
                throw new HistoriaInvalidaException("Debe seleccionar al menos una categoría");
            }

            Usuario administrador = RepoUsuario.ObtenerPorNombreUsuario(nombreAdministrador);
            if (administrador == null)
            {
                throw new NotFoundException("No existe el administrador");
            }

            Historia historia = RepoHistoria.FindById(dtoHistoria.Id);
            if (historia == null)
            {
                throw new NotFoundException("No existe la historia indicada");
            }
            Estado estadoAnterior = historia.Estado;

            List<Categoria> categorias = RepoCategoria.ObtenerPorIds(dtoHistoria.CategoriasIds);
            Historia historiaNueva = MapperHistoria.DTOHistoriaDetalleToHistoria(dtoHistoria, categorias);
            RepoHistoria.Update(dtoHistoria.Id, historiaNueva);

            RepoAuditoria.Add(new Auditoria("Editó la historia '" + historia.Titulo + "'", administrador, historia));

            if (estadoAnterior != Estado.Publicada && historiaNueva.Estado == Estado.Publicada)
            {
                RepoAuditoria.Add(new Auditoria("Publicó la historia '" + historia.Titulo + "'", administrador, historia));
            }
        }
    }
}
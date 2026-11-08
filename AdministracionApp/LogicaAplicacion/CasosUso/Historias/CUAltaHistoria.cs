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
        public IRepositorioUsuario RepoUsuario { get; set; }
        public IRepositorioAuditoria RepoAuditoria { get; set; }

        public CUAltaHistoria(IRepositorioHistoria repoHistoria, IRepositorioCategoria repoCategoria,
            IRepositorioUsuario repoUsuario, IRepositorioAuditoria repoAuditoria)
        {
            RepoHistoria = repoHistoria;
            RepoCategoria = repoCategoria;
            RepoUsuario = repoUsuario;
            RepoAuditoria = repoAuditoria;
        }

        public void Ejecutar(DTOHistoria dtoHistoria, string nombreAdministrador)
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

            List<Categoria> categorias = RepoCategoria.ObtenerPorIds(dtoHistoria.CategoriasIds);
            Historia historia = MapperHistoria.DTOHistoriaToHistoria(dtoHistoria, categorias);
            RepoHistoria.Add(historia);

            RepoAuditoria.Add(new Auditoria("Creó la historia '" + historia.Titulo + "'", administrador, historia));
        }
    }
}
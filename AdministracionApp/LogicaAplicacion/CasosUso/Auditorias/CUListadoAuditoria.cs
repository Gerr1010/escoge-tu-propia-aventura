using CasosDeUso.DTOs.DTOAuditoria;
using CasosDeUso.InterfacesCasosUso.ICUAuditoria;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Auditorias
{
    public class CUListadoAuditoria : ICUListadoAuditoria
    {
        public IRepositorioAuditoria RepoAuditoria { get; set; }

        public CUListadoAuditoria(IRepositorioAuditoria repoAuditoria)
        {
            RepoAuditoria = repoAuditoria;
        }

        public IEnumerable<DTOListadoAuditoria> Ejecutar(int idHistoria, int idAdministrador)
        {
            if (idHistoria < 0 || idAdministrador < 0)
            {
                throw new AuditoriaInvalidaException("Los filtros no son correctos");
            }

            IEnumerable<Auditoria> auditorias = RepoAuditoria.FindFiltradas(idHistoria, idAdministrador);

            return MapperAuditoria.ListadoAuditoriaToListadoDTOAuditoria(auditorias);
        }
    }
}
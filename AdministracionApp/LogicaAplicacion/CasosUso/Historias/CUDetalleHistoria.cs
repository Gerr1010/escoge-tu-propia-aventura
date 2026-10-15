using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUDetalleHistoria : ICUDetalleHistoria
    {
        private IRepositorioHistoria RepoHistoria { get; set; }

        public CUDetalleHistoria(IRepositorioHistoria repoHistoria)
        {
            RepoHistoria = repoHistoria;
        }

        public DTOHistoriaDetalle Ejecutar(int id)
        {
            Historia historia = RepoHistoria.FindById(id);

            if (historia == null)
            {
                throw new HistoriaInvalidaException("No existe la historia indicada");
            }

            return Mappers.MapperHistoria.HistoriaToDTOHistoriaDetalle(historia);
        }
    }
}
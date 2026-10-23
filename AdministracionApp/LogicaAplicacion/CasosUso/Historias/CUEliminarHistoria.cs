using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUEliminarHistoria : ICUEliminarHistoria
    {
        public IRepositorioHistoria RepoHistoria { get; set; }

        public CUEliminarHistoria(IRepositorioHistoria repoHistoria)
        {
            RepoHistoria = repoHistoria;
        }

        public void Ejecutar(int id)
        {
            if (id <= 0)
            {
                throw new HistoriaInvalidaException("El id no es correcto");
            }
            RepoHistoria.Delete(id);
        }
    }
}
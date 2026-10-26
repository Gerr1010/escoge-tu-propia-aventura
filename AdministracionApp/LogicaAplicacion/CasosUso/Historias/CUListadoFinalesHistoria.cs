using CasosDeUso.DTOs.DTOCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CUListadoFinalesHistoria : ICUListadoFinalesHistoria
    {
        public IRepositorioHistoria RepoHistoria { get; set; }

        public CUListadoFinalesHistoria(IRepositorioHistoria repoHistoria)
        {
            RepoHistoria = repoHistoria;
        }

        public IEnumerable<DTOListadoFinal> Ejecutar(int idHistoria)
        {
            if (idHistoria <= 0)
            {
                throw new HistoriaInvalidaException("El id no es correcto");
            }

            IEnumerable<Final> finales = RepoHistoria.FindFinales(idHistoria);

            return MapperCapitulo.ListadoFinalToListadoDTOFinal(finales);
        }
    }
}
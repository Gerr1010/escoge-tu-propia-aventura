using CasosDeUso.DTOs.DTOHistoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Historias
{
    public class CURankingHistoria : ICURankingHistoria
    {
        public IRepositorioLectura RepoLectura { get; set; }

        public CURankingHistoria(IRepositorioLectura repoLectura)
        {
            RepoLectura = repoLectura;
        }

        public IEnumerable<DTORankingHistoria> Ejecutar()
        {
            IEnumerable<Lectura> lecturas = RepoLectura.FindCompletadas();

            return MapperHistoria.RankingToListadoDTORankingHistoria(lecturas);
        }
    }
}
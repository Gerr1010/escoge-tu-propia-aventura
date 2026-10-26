using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Usuarios
{
    public class CURankingUsuario : ICURankingUsuario
    {
        public IRepositorioLectura RepoLectura { get; set; }

        public CURankingUsuario(IRepositorioLectura repoLectura)
        {
            RepoLectura = repoLectura;
        }

        public IEnumerable<DTORankingUsuario> Ejecutar()
        {
            IEnumerable<Lectura> lecturas = RepoLectura.FindCompletadas();

            return MapperUsuario.RankingToListadoDTORanking(lecturas);
        }
    }
}
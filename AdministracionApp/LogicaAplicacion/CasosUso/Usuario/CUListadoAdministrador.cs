using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System.Collections.Generic;

namespace LogicaAplicacion.CasosUso.Usuarios
{
    public class CUListadoAdministrador : ICUListadoAdministrador
    {
        public IRepositorioUsuario RepoUsuario { get; set; }

        public CUListadoAdministrador(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }

        public IEnumerable<DTOListadoUsuario> Ejecutar()
        {
            IEnumerable<Usuario> administradores = RepoUsuario.FindAdministradores();

            return MapperUsuario.ListadoUsuarioToListadoDTOUsuario(administradores);
        }
    }
}
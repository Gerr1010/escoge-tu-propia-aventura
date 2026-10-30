using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Usuarios
{
    public class CULoginUsuario : ICULoginUsuario
    {
        public IRepositorioUsuario RepoUsuario { get; set; }

        public CULoginUsuario(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }

        public DTOUsuarioLogueado Ejecutar(DTOLogin dtoLogin)
        {
            if (dtoLogin == null)
            {
                throw new UsuarioInvalidoException("Datos incorrectos");
            }

            Usuario usuario = RepoUsuario.ObtenerPorNombreUsuario(dtoLogin.NombreUsuario);

            if (usuario == null || usuario.Password.Valor != dtoLogin.Password)
            {
                throw new UsuarioInvalidoException("Usuario o contraseña incorrectos");
            }

            return MapperUsuario.UsuarioToDTOUsuarioLogueado(usuario);
        }
    }
}
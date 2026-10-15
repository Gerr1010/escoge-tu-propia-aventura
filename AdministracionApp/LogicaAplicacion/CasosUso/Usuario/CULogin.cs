using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUso.Logins
{
    public class CULogin : ICULogin
    {
        private IRepositorioUsuario RepoUsuario { get; set; }

        public CULogin(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }

        public Usuario Ejecutar(DTOLogin dtoLogin)
        {
            if (dtoLogin == null)
            {
                throw new ArgumentNullException("Datos incorrectos");
            }

            Usuario usuario = RepoUsuario.ObtenerPorNombreUsuario(dtoLogin.NombreUsuario);

            if (usuario == null)
            {
                throw new UsuarioInvalidoException("Usuario o contraseña incorrectos");
            }

            if (usuario.Password.Valor != dtoLogin.Password)
            {
                throw new UsuarioInvalidoException("Usuario o contraseña incorrectos");
            }

            if (usuario.Rol != Rol.Administrador)
            {
                throw new UsuarioInvalidoException("El usuario no tiene permisos de administrador");
            }

            return usuario;
        }
    }
}
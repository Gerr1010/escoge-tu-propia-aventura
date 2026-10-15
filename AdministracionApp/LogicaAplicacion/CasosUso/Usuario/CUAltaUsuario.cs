using CasosDeUso.DTOs.DTOUsuario;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaAplicacion.CasosUso.Usuarios
{
    public class CUAltaUsuario : ICUAltaUsuario
    {
        private IRepositorioUsuario RepoUsuario { get; set; }

        public CUAltaUsuario(IRepositorioUsuario repoUsuario)
        {
            RepoUsuario = repoUsuario;
        }

        public void Ejecutar(DTOUsuario dtoUsuario)
        {
            if (dtoUsuario == null)
            {
                throw new UsuarioInvalidoException("Datos incorrectos");
            }

            Usuario usuario = Mappers.MapperUsuario.DTOUsuarioToUsuario(dtoUsuario);
            RepoUsuario.Add(usuario);
        }
    }
}
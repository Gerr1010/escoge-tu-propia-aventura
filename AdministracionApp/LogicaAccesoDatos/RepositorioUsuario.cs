using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioUsuario : IRepositorioUsuario
    {
        public EscogeTuAventuraContext Contexto;

        public RepositorioUsuario(EscogeTuAventuraContext contexto)
        {
            Contexto = contexto;
        }

        public void Add(Usuario item)
        {
            Usuario usuarioExistente = FindByNombreUsuario(item.NombreUsuario);
            if (usuarioExistente == null)
            {
                Contexto.Usuarios.Add(item);
                Contexto.SaveChanges();
            }
            else
            {
                throw new UsuarioInvalidoException("Ya existe un usuario con ese nombre de usuario");
            }
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Usuario> FindAll()
        {
            throw new NotImplementedException();
        }

        public Usuario FindById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Usuario item)
        {
            throw new NotImplementedException();
        }

        public Usuario ObtenerPorNombreUsuario(string nombreUsuario)
        {
            return FindByNombreUsuario(nombreUsuario);
        }

        private Usuario FindByNombreUsuario(string nombreUsuario)
        {
            return Contexto.Usuarios
                .Where(usuario => usuario.NombreUsuario == nombreUsuario)
                .SingleOrDefault();
        }

        public IEnumerable<Usuario> FindAdministradores()
        {
            return Contexto.Usuarios
                .Where(usuario => usuario.Rol == Rol.Administrador)
                .ToList();
        }
    }
}
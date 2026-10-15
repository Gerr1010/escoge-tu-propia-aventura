using Excepciones;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;
using LogicaNegocio.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Usuario : IValidable
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public VOEmail Email { get; set; }
        public string NombreUsuario { get; set; }
        public VOPassword Password { get; set; }
        public Rol Rol { get; set; }

        public Usuario(string nombreCompleto, VOEmail email, string nombreUsuario, VOPassword password, Rol rol)
        {
            NombreCompleto = nombreCompleto;
            Email = email;
            NombreUsuario = nombreUsuario;
            Password = password;
            Rol = rol;
            Validar();
        }

        public Usuario() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(NombreCompleto))
                throw new UsuarioInvalidoException("El nombre completo no puede estar vacío");

            if (string.IsNullOrWhiteSpace(NombreUsuario))
                throw new UsuarioInvalidoException("El nombre de usuario no puede estar vacío");
        }
    }
}

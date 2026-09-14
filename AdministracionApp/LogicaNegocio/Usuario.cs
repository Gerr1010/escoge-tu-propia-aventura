using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public class Usuario
    {
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public Rol Rol { get; set; }

        public Usuario(string nombreCompleto, string email, string nombreUsuario, string password, Rol rol)
        {
            NombreCompleto = nombreCompleto;
            Email = email;
            NombreUsuario = nombreUsuario;
            Password = password;
            Rol = rol;
        }

        public Usuario() { }
    }
}

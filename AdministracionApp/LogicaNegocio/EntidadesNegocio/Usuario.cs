using Excepciones;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesDominio;
using LogicaNegocio.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Usuario : IValidable
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre completo es requerido")]
        [StringLength(100, ErrorMessage = "El nombre completo no puede superar los 100 caracteres")]
        public string NombreCompleto { get; set; }
        public VOEmail Email { get; set; }
        [Required(ErrorMessage = "El nombre de usuario es requerido")]
        [StringLength(50, ErrorMessage = "El nombre de usuario no puede superar los 50 caracteres")]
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

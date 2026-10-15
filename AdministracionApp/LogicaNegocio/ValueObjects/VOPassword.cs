using Excepciones;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LogicaNegocio.ValueObjects
{
    [Owned]
    public class VOPassword
    {
        [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres")]
        public string Valor { get; private set; }

        public VOPassword(string valor)
        {
            Valor = valor;
            ValidarDatos();
        }

        public void ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(Valor))
            {
                throw new PasswordInvalidaException("La contraseña no puede estar vacía");
            }
            if (Valor.Trim().Length < 8)
            {
                throw new PasswordInvalidaException("La contraseña debe tener al menos 8 caracteres");
            }

            if (!Valor.Any(char.IsUpper))
            {
                throw new PasswordInvalidaException("La contraseña debe incluir al menos una letra mayúscula");
            }

            if (!Valor.Any(char.IsLower))
            {
                throw new PasswordInvalidaException("La contraseña debe incluir al menos una letra minúscula");
            }

            if (!Valor.Any(char.IsDigit))
            {
                throw new PasswordInvalidaException("La contraseña debe incluir al menos un número");
            }

            if (!Valor.Any(c => !char.IsLetterOrDigit(c)))
            {
                throw new PasswordInvalidaException("La contraseña debe incluir al menos un carácter especial");
            }
        }
    }
}

using Excepciones;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.ValueObjects
{
    [Owned]
    public class VOEmail
    {

        public string Valor { get; private set; }

        public VOEmail(string valor)
        {
            Valor = valor;
            ValidarDatos();
        }

        public void ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(Valor))
            {
                throw new EmailInvalidoException("El email no puede estar vacío");
            }

            if (!Valor.Contains("@") || !Valor.Contains("."))
            {
                throw new EmailInvalidoException("El email no tiene un formato válido");
            }
        }

    }
}

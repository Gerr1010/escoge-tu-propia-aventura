using System;
using System.Collections.Generic;
using System.Text;

namespace Excepciones
{
    public class UsuarioInvalidoException : Exception
    {
        public UsuarioInvalidoException(string mensaje) : base(mensaje) { }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Excepciones
{
    public class EmailInvalidoException : Exception
    {
        public EmailInvalidoException(string mensaje) : base(mensaje) { }
        public EmailInvalidoException(string mensaje, Exception inner) : base(mensaje, inner) { }
    }
}

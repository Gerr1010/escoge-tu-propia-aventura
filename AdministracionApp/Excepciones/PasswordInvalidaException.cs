using System;
using System.Collections.Generic;
using System.Text;

namespace Excepciones
{
    public class PasswordInvalidaException : Exception
    {
        public PasswordInvalidaException(string mensaje) : base(mensaje) { }
        public PasswordInvalidaException(string mensaje, Exception inner) : base(mensaje, inner) { }
    }
}

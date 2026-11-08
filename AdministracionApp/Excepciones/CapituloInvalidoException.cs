using System;
using System.Collections.Generic;
using System.Text;

namespace Excepciones
{
    public class CapituloInvalidoException : Exception
    {
        public CapituloInvalidoException(string mensaje) : base(mensaje) { }
        public CapituloInvalidoException(string mensaje, Exception inner) : base(mensaje, inner) { }

    }
}

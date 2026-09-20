using System;
using System.Collections.Generic;
using System.Text;

namespace Excepciones
{
    public class OpcionInvalidaException : Exception
    {
        public OpcionInvalidaException(string mensaje) : base(mensaje) { }
    }
}

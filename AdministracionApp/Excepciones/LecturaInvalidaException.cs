using System;

namespace Excepciones
{
    public class LecturaInvalidaException : Exception
    {
        public LecturaInvalidaException(string mensaje) : base(mensaje) { }

        public LecturaInvalidaException(string mensaje, Exception inner) : base(mensaje, inner) { }
    }
}
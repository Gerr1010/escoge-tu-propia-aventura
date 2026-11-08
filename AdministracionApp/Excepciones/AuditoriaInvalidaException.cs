using System;

namespace Excepciones
{
    public class AuditoriaInvalidaException : Exception
    {
        public AuditoriaInvalidaException(string mensaje) : base(mensaje) { }

        public AuditoriaInvalidaException(string mensaje, Exception inner) : base(mensaje, inner) { }
    }
}
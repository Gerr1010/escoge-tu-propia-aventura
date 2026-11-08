using System;
using System.Collections.Generic;
using System.Text;

namespace Excepciones
{
    public class CategoriaInvalidaException : Exception
    {
        public CategoriaInvalidaException(string mensaje) : base(mensaje) { }
        public CategoriaInvalidaException(string mensaje, Exception inner) : base(mensaje, inner) { }

    }
}

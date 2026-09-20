using System;
using System.Collections.Generic;
using System.Text;

namespace Excepciones
{
    public class HistoriaInvalidaException : Exception
    {
        public HistoriaInvalidaException(string mensaje) : base(mensaje) { }
    }
}

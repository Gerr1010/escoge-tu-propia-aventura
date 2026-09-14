using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio
{
    public class Final : Capitulo
    {
        public int CantVecesLectoresLlegaron { get; set; }

        public Final(int id, string titulo, string texto, int cantVecesLectoresLlegaron)
            : base(id, titulo, texto)
        {
            CantVecesLectoresLlegaron = cantVecesLectoresLlegaron;
        }

        public Final() { }
    }
}

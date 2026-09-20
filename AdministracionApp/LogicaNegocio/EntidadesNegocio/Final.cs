using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Final : Capitulo
    {
        public int CantVecesLectoresLlegaron { get; set; }

        public Final(string titulo, string texto, Historia historia)
            : base(titulo, texto, historia)
        {
            CantVecesLectoresLlegaron = 0;
            Validar();
        }

        public Final() { }
        public void IncrementarContador()
        {
            CantVecesLectoresLlegaron++;
        }
    }
}

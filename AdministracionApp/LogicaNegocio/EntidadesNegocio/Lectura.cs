using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Lectura : IValidable
    {
        public int Id { get; set; }
        public Usuario Usuario { get; set; }
        public Historia Historia { get; set; }
        public DateTime FechaDeInicio { get; set; }
        public DateTime? FechaFinalizacion { get; set; }
        public Final FinalAlcanzado { get; set; }
        public Capitulo CapituloActual { get; set; }

        public Lectura(Usuario usuario, Historia historia, Capitulo capituloActual)
        {
            Usuario = usuario;
            Historia = historia;
            FechaDeInicio = DateTime.Now;
            CapituloActual = capituloActual;
        }

        public Lectura() { }

        public void Validar()
        {
        }
    }
}

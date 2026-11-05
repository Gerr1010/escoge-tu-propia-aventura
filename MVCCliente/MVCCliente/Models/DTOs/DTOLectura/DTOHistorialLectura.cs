using System;

namespace MVCCliente.Models.DTOs.DTOLectura
{
    public class DTOHistorialLectura
    {
        public int LecturaId { get; set; }
        public string TituloHistoria { get; set; }
        public DateTime FechaInicio { get; set; }
        public bool Completada { get; set; }
        public string TituloFinal { get; set; }
    }
}
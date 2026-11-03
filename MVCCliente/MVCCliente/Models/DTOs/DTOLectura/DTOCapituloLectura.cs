using System.Collections.Generic;

namespace MVCCliente.Models.DTOs.DTOLectura
{
    public class DTOCapituloLectura
    {
        public int LecturaId { get; set; }
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public bool EsFinal { get; set; }
        public List<DTOOpcionLectura> Opciones { get; set; } = new List<DTOOpcionLectura>();
    }
}
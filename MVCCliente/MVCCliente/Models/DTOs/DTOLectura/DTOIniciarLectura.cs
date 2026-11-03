using System.ComponentModel.DataAnnotations;

namespace MVCCliente.Models.DTOs.DTOLectura
{
    public class DTOIniciarLectura
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una historia")]
        public int HistoriaId { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace CasosDeUso.DTOs.DTOLectura
{
    public class DTOAvanzarLectura
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una opción")]
        public int OpcionId { get; set; }
    }
}
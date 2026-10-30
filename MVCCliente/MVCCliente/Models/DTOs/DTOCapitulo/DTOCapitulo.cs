using System.ComponentModel.DataAnnotations;

namespace MVCCliente.Models.DTOs.DTOCapitulo
{
    public class DTOCapitulo
    {
        [Required(ErrorMessage = "El tipo es requerido")]
        [AllowedValues("Intermedio", "Final", ErrorMessage = "El tipo indicado no es válido")]
        public string Tipo { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El texto es requerido")]
        public string Texto { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un capítulo antecedente")]
        public int AntecedenteId { get; set; }

        [Required(ErrorMessage = "El texto de la opción es requerido")]
        [StringLength(200, ErrorMessage = "El texto de la opción no puede superar los 200 caracteres")]
        public string TextoOpcion { get; set; }
    }
}
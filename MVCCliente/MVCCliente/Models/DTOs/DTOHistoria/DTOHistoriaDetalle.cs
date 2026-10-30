using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MVCCliente.Models.DTOs.DTOHistoria
{
    public class DTOHistoriaDetalle
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(100, ErrorMessage = "El título no puede superar los 100 caracteres")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La sinopsis es requerida")]
        [StringLength(500, ErrorMessage = "La sinopsis no puede superar los 500 caracteres")]
        public string Sinopsis { get; set; }

        [AllowedValues("Borrador", "Publicada", ErrorMessage = "El estado indicado no es válido")]
        public string Estado { get; set; }

        public string? Categorias { get; set; }

        [Required(ErrorMessage = "Debe seleccionar al menos una categoría")]
        [Length(1, 100, ErrorMessage = "Debe seleccionar al menos una categoría")]
        public List<int> CategoriasIds { get; set; }

        [Required(ErrorMessage = "El título del capítulo inicial es requerido")]
        [StringLength(100, ErrorMessage = "El título del capítulo inicial no puede superar los 100 caracteres")]
        public string TituloCapituloInicial { get; set; }

        [Required(ErrorMessage = "El texto del capítulo inicial es requerido")]
        public string TextoCapituloInicial { get; set; }
    }
}
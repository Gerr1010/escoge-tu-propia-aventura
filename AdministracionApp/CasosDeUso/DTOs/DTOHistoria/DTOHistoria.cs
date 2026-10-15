using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CasosDeUso.DTOs.DTOHistoria
{
    public class DTOHistoria
    {
        [Required(ErrorMessage = "El título es requerido")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La sinopsis es requerida")]
        public string Sinopsis { get; set; }

        [Required(ErrorMessage = "Debe seleccionar al menos una categoría")]
        public List<int> CategoriasIds { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un capítulo inicial")]
        public int CapituloInicialId { get; set; }
    }
}
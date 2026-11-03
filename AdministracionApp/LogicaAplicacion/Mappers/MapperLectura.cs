using CasosDeUso.DTOs.DTOLectura;
using LogicaNegocio.EntidadesNegocio;
using System.Linq;

namespace LogicaAplicacion.Mappers
{
    public class MapperLectura
    {
        public static DTOCapituloLectura LecturaToDTOCapituloLectura(Lectura lectura)
        {
            Capitulo actual = lectura.CapituloActual;

            DTOCapituloLectura dto = new DTOCapituloLectura()
            {
                LecturaId = lectura.Id,
                Id = actual.Id,
                Titulo = actual.Titulo,
                Texto = actual.Texto,
                EsFinal = actual is Final
            };

            if (actual is Intermedio intermedio)
            {
                dto.Opciones = intermedio.Opciones
                    .Select(o => new DTOOpcionLectura() { Id = o.Id, Texto = o.Texto })
                    .ToList();
            }

            return dto;
        }
    }
}
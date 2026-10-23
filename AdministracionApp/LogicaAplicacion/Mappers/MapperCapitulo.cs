using CasosDeUso.DTOs.DTOCapitulo;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.Mappers
{
    public class MapperCapitulo
    {
        public static IEnumerable<DTOListadoCapitulo> ListadoIntermedioToListadoDTOCapitulo(IEnumerable<Intermedio> intermedios)
        {
            return intermedios.Select(i => new DTOListadoCapitulo
            {
                Id = i.Id,
                Titulo = i.Titulo
            });
        }

        public static Capitulo DTOCapituloToCapitulo(DTOCapitulo dtoCapitulo)
        {
            if (dtoCapitulo == null)
            {
                throw new CapituloInvalidoException("Datos incorrectos");
            }

            switch (dtoCapitulo.Tipo)
            {
                case "Intermedio":
                    return new Intermedio(dtoCapitulo.Titulo, dtoCapitulo.Texto);
                case "Final":
                    return new Final(dtoCapitulo.Titulo, dtoCapitulo.Texto);
                default:
                    throw new CapituloInvalidoException("El tipo indicado no es válido");
            }
        }
    }
}
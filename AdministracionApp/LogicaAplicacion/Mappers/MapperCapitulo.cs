using CasosDeUso.DTOs.DTOCapitulo;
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
    }
}
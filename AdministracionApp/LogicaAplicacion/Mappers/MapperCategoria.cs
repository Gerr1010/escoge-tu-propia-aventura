using CasosDeUso.DTOs.DTOCategoria;
using LogicaNegocio.EntidadesNegocio;

namespace LogicaAplicacion.Mappers
{
    public class MapperCategoria
    {
        public static IEnumerable<DTOListadoCategoria> ListadoCategoriaToListadoDTOCategoria(IEnumerable<Categoria> categorias)
        {
            return categorias.Select(c => new DTOListadoCategoria
            {
                Id = c.Id,
                Nombre = c.Nombre
            });
        }
    }
}
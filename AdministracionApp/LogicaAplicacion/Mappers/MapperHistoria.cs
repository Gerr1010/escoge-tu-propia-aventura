using CasosDeUso.DTOs.DTOHistoria;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.Mappers
{
    public class MapperHistoria
    {
        public static Historia DTOHistoriaToHistoria(DTOHistoria dtoHistoria, List<Categoria> categorias, Intermedio capituloInicial)
        {
            if (dtoHistoria == null)
            {
                throw new HistoriaInvalidaException("Datos incorrectos");
            }

            return new Historia(
                dtoHistoria.Titulo,
                dtoHistoria.Sinopsis,
                categorias,
                capituloInicial
            );
        }

        public static DTOListadoHistoria HistoriaToDTOListadoHistoria(Historia historia)
        {
            return new DTOListadoHistoria
            {
                Id = historia.Id,
                Titulo = historia.Titulo,
                Sinopsis = historia.Sinopsis,
                Estado = historia.Estado.ToString(),
                Categorias = string.Join(", ", historia.Categorias.Select(c => c.Nombre))
            };
        }

        public static IEnumerable<DTOListadoHistoria> ListadoHistoriaToListadoDTOHistoria(IEnumerable<Historia> historias)
        {
            return historias.Select(h => HistoriaToDTOListadoHistoria(h));
        }

        public static DTOHistoriaDetalle HistoriaToDTOHistoriaDetalle(Historia historia)
        {
            return new DTOHistoriaDetalle
            {
                Id = historia.Id,
                Titulo = historia.Titulo,
                Sinopsis = historia.Sinopsis,
                Estado = historia.Estado.ToString(),
                Categorias = string.Join(", ", historia.Categorias.Select(c => c.Nombre)),
                TituloCapituloInicial = historia.CapituloInicial.Titulo,
                TextoCapituloInicial = historia.CapituloInicial.Texto
            };
        }
    }
}
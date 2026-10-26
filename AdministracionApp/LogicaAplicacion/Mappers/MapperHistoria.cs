using CasosDeUso.DTOs.DTOHistoria;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.Mappers
{
    public class MapperHistoria
    {
        // Alta
        public static Historia DTOHistoriaToHistoria(DTOHistoria dtoHistoria, List<Categoria> categorias)
        {
            if (dtoHistoria == null)
            {
                throw new HistoriaInvalidaException("Datos incorrectos");
            }

            return new Historia(
                dtoHistoria.Titulo,
                dtoHistoria.Sinopsis,
                categorias,
                dtoHistoria.TituloCapituloInicial,
                dtoHistoria.TextoCapituloInicial
            );
        }

        // Update
        public static Historia DTOHistoriaDetalleToHistoria(DTOHistoriaDetalle dtoHistoria, List<Categoria> categorias)
        {
            if (dtoHistoria == null)
            {
                throw new HistoriaInvalidaException("Datos incorrectos");
            }

            Estado estado;
            switch (dtoHistoria.Estado)
            {
                case "Borrador":
                    estado = Estado.Borrador;
                    break;
                case "Publicada":
                    estado = Estado.Publicada;
                    break;
                default:
                    throw new HistoriaInvalidaException("El estado indicado no es válido");
            }

            return new Historia()
            {
                Titulo = dtoHistoria.Titulo,
                Sinopsis = dtoHistoria.Sinopsis,
                Categorias = categorias,
                Estado = estado,
                CapituloInicial = new Intermedio(dtoHistoria.TituloCapituloInicial, dtoHistoria.TextoCapituloInicial)
            };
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
                CategoriasIds = historia.Categorias.Select(c => c.Id).ToList(),
                TituloCapituloInicial = historia.CapituloInicial.Titulo,
                TextoCapituloInicial = historia.CapituloInicial.Texto
            };
        }

        public static IEnumerable<DTORankingHistoria> RankingToListadoDTORankingHistoria(IEnumerable<Lectura> lecturasCompletadas)
        {
            return lecturasCompletadas
                .GroupBy(l => l.Historia.Id)
                .Select(g => new DTORankingHistoria
                {
                    Id = g.Key,
                    Titulo = g.First().Historia.Titulo,
                    CantLecturasCompletadas = g.Count()
                })
                .OrderByDescending(r => r.CantLecturasCompletadas);
        }
    }
}
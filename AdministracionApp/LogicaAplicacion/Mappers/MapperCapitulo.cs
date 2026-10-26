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

        public static IEnumerable<DTOListadoFinal> ListadoFinalToListadoDTOFinal(IEnumerable<Final> finales)
        {
            List<Final> lista = finales.ToList();

            int maximo = 0;
            if (lista.Any())
            {
                maximo = lista.OrderByDescending(f => f.CantVecesLectoresLlegaron).First().CantVecesLectoresLlegaron;
            }

            return lista
                .OrderByDescending(f => f.CantVecesLectoresLlegaron)
                .Select(f => new DTOListadoFinal
                {
                    Id = f.Id,
                    Titulo = f.Titulo,
                    CantVecesAlcanzado = f.CantVecesLectoresLlegaron,
                    EsMasAlcanzado = maximo > 0 && f.CantVecesLectoresLlegaron == maximo
                });
        }
    }
}
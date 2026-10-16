using CasosDeUso.DTOs.DTOCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Capitulos
{
    public class CUAltaCapitulo : ICUAltaCapitulo
    {
        public IRepositorioCapitulo RepoCapitulo { get; set; }

        public CUAltaCapitulo(IRepositorioCapitulo repoCapitulo)
        {
            RepoCapitulo = repoCapitulo;
        }

        public void Ejecutar(DTOCapitulo dtoCapitulo)
        {
            if (dtoCapitulo == null)
            {
                throw new CapituloInvalidoException("Datos incorrectos");
            }

            if (dtoCapitulo.Tipo == "Final" && dtoCapitulo.AntecedenteId <= 0)
            {
                throw new CapituloInvalidoException("Un capítulo final debe tener un capítulo antecedente");
            }

            if (dtoCapitulo.AntecedenteId <= 0 && !string.IsNullOrWhiteSpace(dtoCapitulo.TextoOpcion))
            {
                throw new CapituloInvalidoException("No se puede ingresar un texto de opción sin elegir un capítulo antecedente");
            }

            Capitulo capitulo = MapperCapitulo.DTOCapituloToCapitulo(dtoCapitulo);

            if (dtoCapitulo.AntecedenteId > 0)
            {
                if (string.IsNullOrWhiteSpace(dtoCapitulo.TextoOpcion))
                {
                    throw new CapituloInvalidoException("El texto de la opción es requerido");
                }

                Intermedio antecedente = RepoCapitulo.FindIntermedioById(dtoCapitulo.AntecedenteId);
                if (antecedente == null)
                {
                    throw new CapituloInvalidoException("El capítulo antecedente no existe o es de tipo final");
                }

                Opcion opcion = new Opcion(dtoCapitulo.TextoOpcion, antecedente, capitulo);
                antecedente.AgregarOpcion(opcion);
            }

            RepoCapitulo.Add(capitulo);
        }
    }
}
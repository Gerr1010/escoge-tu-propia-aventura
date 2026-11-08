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
        public IRepositorioUsuario RepoUsuario { get; set; }
        public IRepositorioAuditoria RepoAuditoria { get; set; }

        public CUAltaCapitulo(IRepositorioCapitulo repoCapitulo, IRepositorioUsuario repoUsuario,
            IRepositorioAuditoria repoAuditoria)
        {
            RepoCapitulo = repoCapitulo;
            RepoUsuario = repoUsuario;
            RepoAuditoria = repoAuditoria;
        }

        public void Ejecutar(DTOCapitulo dtoCapitulo, string nombreAdministrador)
        {
            if (dtoCapitulo == null)
            {
                throw new CapituloInvalidoException("Datos incorrectos");
            }

            Usuario administrador = RepoUsuario.ObtenerPorNombreUsuario(nombreAdministrador);
            if (administrador == null)
            {
                throw new NotFoundException("No existe el administrador");
            }

            Intermedio antecedente = RepoCapitulo.FindIntermedioById(dtoCapitulo.AntecedenteId);
            if (antecedente == null)
            {
                throw new CapituloInvalidoException("El capítulo antecedente no existe o es de tipo final");
            }

            Capitulo capitulo = MapperCapitulo.DTOCapituloToCapitulo(dtoCapitulo);

            Opcion opcion = new Opcion(dtoCapitulo.TextoOpcion, antecedente, capitulo);
            antecedente.AgregarOpcion(opcion);

            RepoCapitulo.Add(capitulo);

            RepoAuditoria.Add(new Auditoria("Creó el capítulo '" + capitulo.Titulo + "' (" + dtoCapitulo.Tipo + ")", administrador, null));
        }
    }
}
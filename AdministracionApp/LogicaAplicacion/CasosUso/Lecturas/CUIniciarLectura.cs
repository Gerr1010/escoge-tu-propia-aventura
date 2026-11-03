using CasosDeUso.DTOs.DTOLectura;
using CasosDeUso.InterfacesCasosUso.ICULectura;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Lecturas
{
    public class CUIniciarLectura : ICUIniciarLectura
    {
        public IRepositorioLectura RepoLectura { get; set; }
        public IRepositorioHistoria RepoHistoria { get; set; }
        public IRepositorioUsuario RepoUsuario { get; set; }

        public CUIniciarLectura(IRepositorioLectura repoLectura, IRepositorioHistoria repoHistoria, IRepositorioUsuario repoUsuario)
        {
            RepoLectura = repoLectura;
            RepoHistoria = repoHistoria;
            RepoUsuario = repoUsuario;
        }

        public DTOCapituloLectura Ejecutar(string nombreUsuario, int idHistoria)
        {
            if (idHistoria <= 0)
            {
                throw new HistoriaInvalidaException("El id de la historia no es correcto");
            }

            Usuario usuario = RepoUsuario.ObtenerPorNombreUsuario(nombreUsuario);
            if (usuario == null)
            {
                throw new NotFoundException("No existe el usuario");
            }

            Historia historia = RepoHistoria.FindById(idHistoria);
            if (historia == null)
            {
                throw new NotFoundException("No existe la historia indicada");
            }

            if (historia.Estado != Estado.Publicada)
            {
                throw new ConflictException("La historia no está publicada");
            }

            Lectura lectura = new Lectura(usuario, historia, historia.CapituloInicial);
            RepoLectura.Add(lectura);

            //lo vuelvo a buscar porque al agregarlo no se cargan las opciones del capítulo inicial
            Lectura lecturaCargada = RepoLectura.FindById(lectura.Id);

            return MapperLectura.LecturaToDTOCapituloLectura(lecturaCargada);
        }
    }
}
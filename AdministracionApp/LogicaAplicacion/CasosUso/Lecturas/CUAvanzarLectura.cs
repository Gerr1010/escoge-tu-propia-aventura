using CasosDeUso.DTOs.DTOLectura;
using CasosDeUso.InterfacesCasosUso.ICULectura;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Lecturas
{
    public class CUAvanzarLectura : ICUAvanzarLectura
    {
        public IRepositorioLectura RepoLectura { get; set; }

        public CUAvanzarLectura(IRepositorioLectura repoLectura)
        {
            RepoLectura = repoLectura;
        }

        public DTOCapituloLectura Ejecutar(string nombreUsuario, int idLectura, int idOpcion)
        {
            if (idLectura <= 0 || idOpcion <= 0)
            {
                throw new LecturaInvalidaException("Los datos de la lectura no son correctos");
            }

            Lectura lectura = RepoLectura.FindById(idLectura);

            //si la lectura es de otro usuario se toma como si no existiera
            if (lectura == null || lectura.Usuario.NombreUsuario != nombreUsuario)
            {
                throw new NotFoundException("No existe la lectura indicada");
            }

            lectura.Avanzar(idOpcion);
            RepoLectura.Update(idLectura, lectura);

            //lo vuelvo a buscar porque al actualizarlo no se cargan las opciones del capítulo actual
            Lectura lecturaCargada = RepoLectura.FindById(idLectura);

            return MapperLectura.LecturaToDTOCapituloLectura(lecturaCargada);
        }
    }
}
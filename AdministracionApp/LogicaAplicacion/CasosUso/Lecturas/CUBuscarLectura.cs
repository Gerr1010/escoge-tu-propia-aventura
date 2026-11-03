using CasosDeUso.DTOs.DTOLectura;
using CasosDeUso.InterfacesCasosUso.ICULectura;
using Excepciones;
using LogicaAplicacion.Mappers;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Lecturas
{
    public class CUBuscarLectura : ICUBuscarLectura
    {
        public IRepositorioLectura RepoLectura { get; set; }

        public CUBuscarLectura(IRepositorioLectura repoLectura)
        {
            RepoLectura = repoLectura;
        }

        public DTOCapituloLectura Ejecutar(string nombreUsuario, int idLectura)
        {
            if (idLectura <= 0)
            {
                throw new LecturaInvalidaException("El id de la lectura no es correcto");
            }

            Lectura lectura = RepoLectura.FindById(idLectura);

            if (lectura == null || lectura.Usuario.NombreUsuario != nombreUsuario)
            {
                throw new NotFoundException("No existe la lectura indicada");
            }

            return MapperLectura.LecturaToDTOCapituloLectura(lectura);
        }
    }
}
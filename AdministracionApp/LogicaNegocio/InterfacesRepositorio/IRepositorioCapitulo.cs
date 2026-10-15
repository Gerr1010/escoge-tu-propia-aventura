using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioCapitulo : IRepository<Capitulo>
{
    IEnumerable<Intermedio> FindAllIntermedios();
    Intermedio FindIntermedioById(int id);
}
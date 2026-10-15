using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioCategoria : IRepositorioCategoria
    {
        public EscogeTuAventuraContext Contexto;

        public RepositorioCategoria(EscogeTuAventuraContext contexto)
        {
            Contexto = contexto;
        }

        public void Add(Categoria item)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Categoria> FindAll()
        {
            return Contexto.Categorias.ToList();
        }

        public Categoria FindById(int id)
        {
            return Contexto.Categorias.FirstOrDefault(c => c.Id == id);
        }

        public void Update(int id, Categoria item)
        {
            throw new NotImplementedException();
        }

        public List<Categoria> ObtenerPorIds(List<int> ids)
        {
            return Contexto.Categorias.Where(c => ids.Contains(c.Id)).ToList();
        }
    }
}
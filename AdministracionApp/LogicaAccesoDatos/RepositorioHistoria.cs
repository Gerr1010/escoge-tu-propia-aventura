using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioHistoria : IRepositorioHistoria
    {
        public EscogeTuAventuraContext Contexto;

        public RepositorioHistoria(EscogeTuAventuraContext contexto)
        {
            Contexto = contexto;
        }

        public void Add(Historia item)
        {
            Contexto.Historias.Add(item);
            Contexto.SaveChanges();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Historia> FindAll()
        {
            return Contexto.Historias
                .Include(h => h.Categorias)
                .ToList();
        }

        public Historia FindById(int id)
        {
            return Contexto.Historias
                .Include(h => h.Categorias)
                .Include(h => h.CapituloInicial)
                .FirstOrDefault(h => h.Id == id);
        }

        public void Update(int id, Historia item)
        { 
            throw new NotImplementedException();
        }
    }
}
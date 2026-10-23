using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioCapitulo : IRepositorioCapitulo
    {
        public EscogeTuAventuraContext Contexto;

        public RepositorioCapitulo(EscogeTuAventuraContext contexto)
        {
            Contexto = contexto;
        }

        public void Add(Capitulo item)
        {
            Contexto.Capitulos.Add(item);
            Contexto.SaveChanges();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Capitulo> FindAll()
        {
            throw new NotImplementedException();
        }

        public Capitulo FindById(int id)
        {
            return Contexto.Capitulos.FirstOrDefault(c => c.Id == id);
        }

        public void Update(int id, Capitulo item)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Intermedio> FindAllIntermedios()
        {
            return Contexto.Capitulos.OfType<Intermedio>().ToList();
        }

        public Intermedio FindIntermedioById(int id)
        {
            return Contexto.Capitulos
                .OfType<Intermedio>()
                .FirstOrDefault(c => c.Id == id);
        }
    }
}
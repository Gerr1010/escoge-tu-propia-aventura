using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioLectura : IRepositorioLectura
    {
        public EscogeTuAventuraContext Contexto;

        public RepositorioLectura(EscogeTuAventuraContext contexto)
        {
            Contexto = contexto;
        }

        public void Add(Lectura item)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Lectura> FindAll()
        {
            throw new NotImplementedException();
        }

        public Lectura FindById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Lectura item)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Lectura> FindCompletadas()
        {
            return Contexto.Lecturas
                .Include(l => l.Usuario)
                .Include(l => l.Historia)
                .Where(l => l.FinalAlcanzado != null)
                .ToList();
        }
    }
}
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoDatos
{
    public class RepositorioAuditoria : IRepositorioAuditoria
    {
        public EscogeTuAventuraContext Contexto;

        public RepositorioAuditoria(EscogeTuAventuraContext contexto)
        {
            Contexto = contexto;
        }

        public void Add(Auditoria item)
        {
            Contexto.Auditorias.Add(item);
            Contexto.SaveChanges();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Auditoria> FindAll()
        {
            throw new NotImplementedException();
        }

        public Auditoria FindById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Auditoria item)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Auditoria> FindFiltradas(int idHistoria, int idAdministrador)
        {
            //Las acciones sobre capítulos se guardan sin historia (HistoriaId nulo), porque un capítulo
            //no pertenece a una sola historia. Por eso, al filtrar por una historia (idHistoria distinto de 0)
            //esas acciones no aparecen: solo se ven sin filtro de historia o filtrando por administrador.
            return Contexto.Auditorias
                .Include(a => a.Administrador)
                .Include(a => a.Historia)
                .Where(a => (idHistoria == 0 || (a.Historia != null && a.Historia.Id == idHistoria))
                         && (idAdministrador == 0 || a.Administrador.Id == idAdministrador))
                .OrderByDescending(a => a.Fecha)
                .ToList();
        }
    }
}
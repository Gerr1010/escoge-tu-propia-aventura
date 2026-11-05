using Excepciones;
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
            Contexto.Lecturas.Add(item);
            Contexto.SaveChanges();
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
            Lectura lectura = Contexto.Lecturas
                .Include(l => l.Usuario)
                .Include(l => l.Historia)
                .Include(l => l.CapituloActual)
                .Include(l => l.FinalAlcanzado)
                .FirstOrDefault(l => l.Id == id);

            if (lectura != null)
            {
                //se cargan las opciones del capítulo actual, con el capítulo al que lleva cada una
                Contexto.Opciones
                    .Include(o => o.CapituloDestino)
                    .Where(o => o.CapituloOrigen.Id == lectura.CapituloActual.Id)
                    .ToList();
            }

            return lectura;
        }

        public void Update(int id, Lectura item)
        {
            if (id <= 0)
            {
                throw new LecturaInvalidaException("El id de la lectura no es correcto");
            }

            Lectura lecturaBuscada = FindById(id);
            if (lecturaBuscada == null)
            {
                throw new NotFoundException("No existe la lectura indicada");
            }

            lecturaBuscada.CapituloActual = item.CapituloActual;
            lecturaBuscada.FechaFinalizacion = item.FechaFinalizacion;
            lecturaBuscada.FinalAlcanzado = item.FinalAlcanzado;

            Contexto.SaveChanges();
        }

        public IEnumerable<Lectura> FindCompletadas()
        {
            return Contexto.Lecturas
                .Include(l => l.Usuario)
                .Include(l => l.Historia)
                .Where(l => l.FinalAlcanzado != null)
                .ToList();
        }

        public IEnumerable<Lectura> FindPorUsuarioYMes(string nombreUsuario, int mes, int anio)
        {
            return Contexto.Lecturas
                .Include(l => l.Historia)
                .Include(l => l.FinalAlcanzado)
                .Where(l => l.Usuario.NombreUsuario == nombreUsuario
                         && l.FechaDeInicio.Month == mes
                         && l.FechaDeInicio.Year == anio)
                .OrderByDescending(l => l.FechaDeInicio)
                .ToList();
        }
    }
}
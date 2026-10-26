using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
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
            Historia historia = Contexto.Historias.SingleOrDefault(h => h.Id == id);
            if (historia == null)
            {
                throw new HistoriaInvalidaException("No existe la historia indicada");
            }

            bool tieneLecturas = Contexto.Lecturas.Any(l => l.Historia.Id == id);
            if (tieneLecturas)
            {
                throw new HistoriaInvalidaException("No se puede eliminar la historia porque tiene lecturas asociadas");
            }

            Contexto.Historias.Remove(historia);
            Contexto.SaveChanges();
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
            if (id <= 0)
            {
                throw new HistoriaInvalidaException("El id de la historia no puede ser menor o igual a cero");
            }

            Historia historiaBuscada = FindById(id);
            if (historiaBuscada == null)
            {
                throw new HistoriaInvalidaException("No existe una historia con ese id");
            }

            //al publicar, la estructura de la historia tiene que estar completa
            if (item.Estado == Estado.Publicada)
            {
                //se cargan en memoria los intermedios con sus opciones, para poder recorrerlos
                Contexto.Capitulos.OfType<Intermedio>()
                    .Include(c => c.Opciones)
                    .ThenInclude(o => o.CapituloDestino)
                    .ToList();

                historiaBuscada.ValidarEstructura();
            }

            //el capítulo inicial no se puede modificar si ya tiene capítulos enlazados
            Intermedio inicial = historiaBuscada.CapituloInicial;
            bool cambioInicial = inicial.Titulo != item.CapituloInicial.Titulo
                              || inicial.Texto != item.CapituloInicial.Texto;

            if (cambioInicial)
            {
                bool tieneEnlazados = Contexto.Opciones.Any(o => o.CapituloOrigen.Id == inicial.Id);
                if (tieneEnlazados)
                {
                    throw new HistoriaInvalidaException("No se puede modificar el capítulo inicial porque ya tiene capítulos enlazados");
                }
                inicial.Titulo = item.CapituloInicial.Titulo;
                inicial.Texto = item.CapituloInicial.Texto;
                inicial.Validar();
            }

            historiaBuscada.Titulo = item.Titulo;
            historiaBuscada.Sinopsis = item.Sinopsis;
            historiaBuscada.Categorias = item.Categorias;
            historiaBuscada.Estado = item.Estado;

            historiaBuscada.Validar();

            Contexto.SaveChanges();
        }

        public IEnumerable<Final> FindFinales(int idHistoria)
        {
            Historia historia = FindById(idHistoria);
            if (historia == null)
            {
                throw new NotFoundException("No existe la historia indicada");
            }

            //cargo en memoria los intermedios con sus opciones, para poder recorrerlos
            Contexto.Capitulos.OfType<Intermedio>()
                .Include(c => c.Opciones)
                .ThenInclude(o => o.CapituloDestino)
                .ToList();

            return historia.ObtenerFinales();
        }
    }
}
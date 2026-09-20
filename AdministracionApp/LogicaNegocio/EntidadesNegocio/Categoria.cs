using Excepciones;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.EntidadesNegocio
{
    public class Categoria : IValidable
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public Categoria(string nombre)
        {
            Nombre = nombre;
            Validar();
        }

        public Categoria() { }

        public void Validar()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
                throw new CategoriaInvalidaException("El nombre de la categoría no puede estar vacío");
        }
    }
}

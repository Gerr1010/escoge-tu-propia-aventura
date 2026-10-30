using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTOs.DTOUsuario
{
    public class DTOUsuarioLogueado
    {
        public string NombreUsuario { get; set; }
        public string Rol { get; set; }
        public string Token { get; set; }
    }
}

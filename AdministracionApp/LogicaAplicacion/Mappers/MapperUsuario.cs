using CasosDeUso.DTOs.DTOUsuario;
using Excepciones;
using LogicaNegocio.EntidadesNegocio;
using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects;
using System;

namespace LogicaAplicacion.Mappers
{
    public class MapperUsuario
    {
        public static Usuario DTOUsuarioToUsuario(DTOUsuario dtoUsuario)
        {
            if (dtoUsuario == null)
            {
                throw new UsuarioInvalidoException("Datos incorrectos");
            }

            Rol rol;
            switch (dtoUsuario.Rol)
            {
                case "Administrador":
                    rol = Rol.Administrador;
                    break;
                case "Lector":
                    rol = Rol.Lector;
                    break;
                default:
                    throw new UsuarioInvalidoException("El rol indicado no es válido");
            }

            return new Usuario(
                dtoUsuario.NombreCompleto,
                new VOEmail(dtoUsuario.Email),
                dtoUsuario.NombreUsuario,
                new VOPassword(dtoUsuario.Password),
                rol
            );
        }
    }
}
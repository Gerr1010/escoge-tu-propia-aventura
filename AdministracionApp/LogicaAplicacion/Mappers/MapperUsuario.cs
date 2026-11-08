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

        public static IEnumerable<DTORankingUsuario> RankingToListadoDTORanking(IEnumerable<Lectura> lecturasCompletadas)
        {
            return lecturasCompletadas
                .GroupBy(l => l.Usuario.Id)
                .Select(g => new DTORankingUsuario
                {
                    NombreUsuario = g.First().Usuario.NombreUsuario,
                    NombreCompleto = g.First().Usuario.NombreCompleto,
                    CantHistoriasLeidas = g.Select(l => l.Historia.Id).Distinct().Count()
                })
                .OrderByDescending(r => r.CantHistoriasLeidas);
        }

        public static DTOUsuarioLogueado UsuarioToDTOUsuarioLogueado(Usuario usuario)
        {
            return new DTOUsuarioLogueado()
            {
                NombreUsuario = usuario.NombreUsuario,
                Rol = usuario.Rol.ToString()
            };
        }

        public static IEnumerable<DTOListadoUsuario> ListadoUsuarioToListadoDTOUsuario(IEnumerable<Usuario> usuarios)
        {
            return usuarios.Select(u => new DTOListadoUsuario
            {
                Id = u.Id,
                NombreUsuario = u.NombreUsuario,
                NombreCompleto = u.NombreCompleto
            });
        }
    }
}
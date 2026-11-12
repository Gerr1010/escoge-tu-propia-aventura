using CasosDeUso.InterfacesCasosUso.ICUAuditoria;
using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCategoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using LogicaAccesoDatos;
using LogicaAplicacion.CasosUso.Auditorias;
using LogicaAplicacion.CasosUso.Capitulos;
using LogicaAplicacion.CasosUso.Categorias;
using LogicaAplicacion.CasosUso.Historias;
using LogicaAplicacion.CasosUso.Logins;
using LogicaAplicacion.CasosUso.Usuarios;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;

namespace WebMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
            builder.Services.AddScoped<ICULogin, CULogin>();
            builder.Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
            builder.Services.AddScoped<IRepositorioHistoria, RepositorioHistoria>();
            builder.Services.AddScoped<IRepositorioCategoria, RepositorioCategoria>();
            builder.Services.AddScoped<ICUAltaHistoria, CUAltaHistoria>();
            builder.Services.AddScoped<ICUBuscarHistoria, CUBuscarHistoria>();
            builder.Services.AddScoped<IRepositorioCapitulo, RepositorioCapitulo>();
            builder.Services.AddScoped<ICUListadoHistoria, CUListadoHistoria>();
            builder.Services.AddScoped<ICUListadoCategoria, CUListadoCategoria>();
            builder.Services.AddScoped<ICUListadoIntermedio, CUListadoIntermedio>();
            builder.Services.AddScoped<ICUEliminarHistoria, CUEliminarHistoria>();
            builder.Services.AddScoped<ICUModificarHistoria, CUModificarHistoria>();
            builder.Services.AddScoped<ICUAltaCapitulo, CUAltaCapitulo>();
            builder.Services.AddScoped<ICUListadoFinalesHistoria, CUListadoFinalesHistoria>();
            builder.Services.AddScoped<IRepositorioLectura, RepositorioLectura>();
            builder.Services.AddScoped<ICURankingUsuario, CURankingUsuario>();
            builder.Services.AddScoped<ICURankingHistoria, CURankingHistoria>();
            builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoria>();
            builder.Services.AddScoped<ICUListadoAuditoria, CUListadoAuditoria>();
            builder.Services.AddScoped<ICUListadoAdministrador, CUListadoAdministrador>();

            string cadenaConexion = builder.Configuration.GetConnectionString("CadenaConexion");

            builder.Services.AddDbContext<EscogeTuAventuraContext>(options =>
                options.UseSqlServer(cadenaConexion));

            builder.Services.AddSession();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseSession();

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
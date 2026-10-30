using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCategoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using LogicaAccesoDatos;
using LogicaAplicacion.CasosUso.Capitulos;
using LogicaAplicacion.CasosUso.Categorias;
using LogicaAplicacion.CasosUso.Historias;
using LogicaAplicacion.CasosUso.Logins;
using LogicaAplicacion.CasosUso.Usuarios;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;

namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
            builder.Services.AddScoped<ICULogin, CULogin>();
            builder.Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
            builder.Services.AddScoped<IRepositorioHistoria, RepositorioHistoria>();
            builder.Services.AddScoped<IRepositorioCategoria, RepositorioCategoria>();
            builder.Services.AddScoped<IRepositorioCapitulo, RepositorioCapitulo>();
            builder.Services.AddScoped<IRepositorioLectura, RepositorioLectura>();
            builder.Services.AddScoped<ICUAltaHistoria, CUAltaHistoria>();
            builder.Services.AddScoped<ICUBuscarHistoria, CUBuscarHistoria>();
            builder.Services.AddScoped<ICUListadoHistoria, CUListadoHistoria>();
            builder.Services.AddScoped<ICUListadoCategoria, CUListadoCategoria>();
            builder.Services.AddScoped<ICUListadoIntermedio, CUListadoIntermedio>();
            builder.Services.AddScoped<ICUEliminarHistoria, CUEliminarHistoria>();
            builder.Services.AddScoped<ICUModificarHistoria, CUModificarHistoria>();
            builder.Services.AddScoped<ICUAltaCapitulo, CUAltaCapitulo>();
            builder.Services.AddScoped<ICUListadoFinalesHistoria, CUListadoFinalesHistoria>();
            builder.Services.AddScoped<ICURankingUsuario, CURankingUsuario>();
            builder.Services.AddScoped<ICURankingHistoria, CURankingHistoria>();

            string cadenaConexion = builder.Configuration.GetConnectionString("CadenaConexion");

            builder.Services.AddDbContext<EscogeTuAventuraContext>(options =>
                options.UseSqlServer(cadenaConexion));

            // Swagger (reemplaza a AddOpenApi)
            builder.Services.AddSwaggerGen(opt => opt.IncludeXmlComments("WebApi.xml"));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("PermitirFrontEnd",
                    policy => policy.WithOrigins("http://localhost:5166")
                                    .AllowAnyHeader()
                                    .AllowAnyMethod());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    // Cambia la ruta base de Swagger UI
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API v1");
                    c.RoutePrefix = string.Empty; // esto hace que se abra en "/"
                });
            }

            app.UseHttpsRedirection();

            app.UseCors("PermitirFrontEnd");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
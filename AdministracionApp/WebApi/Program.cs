
using System.Runtime.InteropServices;

namespace WebApi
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


            string cadenaConexion = builder.Configuration.GetConnectionString("CadenaConexion");

            builder.Services.AddDbContext<EscogeTuAventuraContext>(options =>
                options.UseSqlServer(cadenaConexion));

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

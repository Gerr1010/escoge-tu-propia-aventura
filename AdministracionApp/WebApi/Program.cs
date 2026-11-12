using CasosDeUso.InterfacesCasosUso.ICUCapitulo;
using CasosDeUso.InterfacesCasosUso.ICUCategoria;
using CasosDeUso.InterfacesCasosUso.ICUHistoria;
using CasosDeUso.InterfacesCasosUso.ICULectura;
using CasosDeUso.InterfacesCasosUso.ICUUsuario;
using LogicaAccesoDatos;
using LogicaAplicacion.CasosUso.Capitulos;
using LogicaAplicacion.CasosUso.Categorias;
using LogicaAplicacion.CasosUso.Historias;
using LogicaAplicacion.CasosUso.Lecturas;
using LogicaAplicacion.CasosUso.Logins;
using LogicaAplicacion.CasosUso.Usuarios;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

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
            builder.Services.AddScoped<ICULoginUsuario, CULoginUsuario>();
            builder.Services.AddScoped<ICUListadoHistoriaPublicada, CUListadoHistoriaPublicada>();
            builder.Services.AddScoped<ICUIniciarLectura, CUIniciarLectura>();
            builder.Services.AddScoped<ICUAvanzarLectura, CUAvanzarLectura>();
            builder.Services.AddScoped<ICUBuscarLectura, CUBuscarLectura>();
            builder.Services.AddScoped<ICUHistorialLecturas, CUHistorialLecturas>();
            builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoria>();

            string cadenaConexion = builder.Configuration.GetConnectionString("CadenaConexion");

            builder.Services.AddDbContext<EscogeTuAventuraContext>(options =>
                options.UseSqlServer(cadenaConexion));

            builder.Services.AddSwaggerGen(opt =>
            {
                opt.IncludeXmlComments("WebApi.xml");

                opt.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "JWT Authorization header using the Bearer scheme."
                });

                opt.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("bearer", document)] = []
                });
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("PermitirFrontEnd",
                    policy => policy.WithOrigins("http://localhost:5166")
                                    .AllowAnyHeader()
                                    .AllowAnyMethod());
            });

            ////Comienza JWT////
            var claveSecreta = "ZWRpw6fDo28gZW0gY29tcHV0YWRvcmE=";

            builder.Services.AddAuthentication(aut =>
            {
                aut.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                aut.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(aut =>
            {
                aut.RequireHttpsMetadata = false;
                aut.SaveToken = true;
                aut.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.ASCII.GetBytes(claveSecreta)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true
                };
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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
# Escoge tu propia aventura

Sistema web para crear, publicar y leer **historias interactivas** donde el lector elige cómo sigue la historia en cada capítulo. Está dividido en dos aplicaciones:

- **Administración** (ASP.NET Core MVC): gestión de historias, capítulos, usuarios, auditoría y reportes.
- **Lectura**: una **Web API REST protegida con JWT** y un **cliente MVC** que la consume para que los lectores recorran las historias.

> Obligatorio de Programación 3 — Analista en Tecnologías de la Información, Universidad ORT Uruguay (2026).

---

## Funcionalidades

### Administración
- Login de administradores con sesión y filtro de acceso (`ActionFilterAttribute`) que protege las pantallas.
- Alta, baja, modificación y listado de historias con categorías (relación muchos a muchos).
- Alta de capítulos enlazados a un capítulo antecedente mediante opciones.
- **Validación de estructura al publicar**: recorrido recursivo desde el capítulo inicial que verifica que todos los caminos lleguen a un final.
- **Auditoría** de creación, edición y publicación de historias y capítulos, con filtros por historia y administrador.
- Reportes: historias más leídas, ranking de usuarios lectores y final más alcanzado por historia.
- Modo claro / oscuro.

### Lectura (Web API + cliente MVC)
- Login con **JWT** y roles (Administrador / Lector); endpoints protegidos con `[Authorize]`.
- Listado de historias publicadas con filtro por categoría.
- Lectura interactiva: iniciar una lectura, avanzar eligiendo opciones y registrar el final alcanzado.
- Historial de lecturas del usuario por mes y año.
- Documentación de la API con **Swagger**.

---

## Tecnologías

| Área | Herramientas |
|---|---|
| Lenguaje y framework | C#, .NET 10, ASP.NET Core MVC, ASP.NET Core Web API |
| Acceso a datos | Entity Framework Core (Code First, migraciones), LINQ |
| Base de datos | SQL Server (LocalDB) |
| Seguridad | JWT (HmacSha256), sesiones, autorización por roles |
| API | REST, Swagger / OpenAPI, CORS, HttpClient + Newtonsoft.Json en el cliente |
| Control de versiones | Git y GitHub: una rama por funcionalidad, pull requests y Conventional Commits |

---

## Arquitectura

La solución de Administración sigue una arquitectura en capas inspirada en **Clean Architecture** y **DDD**, aplicando principios **SOLID** e inyección de dependencias:

```
AdministracionApp/
├── LogicaNegocio        → Entidades, Value Objects, enums e interfaces de repositorio
├── CasosDeUso           → Interfaces de casos de uso y DTOs
├── LogicaAplicacion     → Implementación de los casos de uso
├── LogicaAccesoDatos    → DbContext de EF Core, repositorios y migraciones
├── Excepciones          → Excepciones específicas por entidad (404, 409, validación)
├── WebMVC               → Aplicación de Administración
└── WebApi               → API REST de Lectura (JWT + Swagger)

MVCCliente/              → Cliente MVC que consume la Web API
```

---

## Cómo ejecutarlo

**Requisitos:** Visual Studio 2022 o posterior, SDK de .NET 10, SQL Server LocalDB.

1. Clonar el repositorio:
   ```
   git clone https://github.com/Gerr1010/escoge-tu-propia-aventura.git
   ```
2. Abrir `AdministracionApp/AdministracionApp.slnx`.
3. Crear la base de datos desde la **Consola del Administrador de paquetes**, con `LogicaAccesoDatos` como proyecto predeterminado:
   ```
   Update-Database
   ```
4. Ejecutar `AdministracionApp/InsertCategorias.sql` sobre la base `EscogeTuAventuraDB`.
5. Ejecutar **WebMVC** para la administración, o **WebApi** (se abre Swagger en la raíz) junto con la solución `MVCCliente/MVCCliente.slnx` para la lectura.

---

## Autor

**Germán Paesch** — Estudiante de Analista en TI, Universidad ORT Uruguay
[LinkedIn](https://www.linkedin.com/in/german-paesch/)

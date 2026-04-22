# 🚀 Proyecto "Final Boss": Sistema Enterprise ERP (Módulo RRHH y Nómina)

Este es el documento maestro para construir tu proyecto definitivo de portafolio en .NET. Un proyecto que no solo funciona, sino que demuestra que entiendes **cómo se construye software a nivel empresarial**. Las empresas buscan desarrolladores que entiendan la separación de responsabilidades, la seguridad y el rendimiento.

---

## 🏗️ 1. Arquitectura de Software: Clean Architecture (Arquitectura Limpia)

Has estado usando la arquitectura clásica de N-Capas (Controlador -> Servicio -> Repositorio). Ahora daremos el salto a **Clean Architecture**. La regla de oro aquí es: **Las dependencias siempre apuntan hacia adentro, hacia el Dominio.**

Imagina una cebolla con 4 capas:

### 🟢 Capa 1 (El Núcleo): `ERP.Domain`
Esta es la capa más profunda. **No depende de absolutamente nada.**
*   **Qué contiene:** Tus entidades base (`Empleado.cs`, `Nómina.cs`), Enumeradores (`EstadoContrato.cs`), y Excepciones personalizadas de negocio (`EmpleadoNoElegibleException.cs`).
*   **Regla de Oro:** Si ves un `using Microsoft.EntityFrameworkCore;` o `using Microsoft.AspNetCore...` aquí, **está mal**. Esta capa debe ser C# puro (POCOs - Plain Old CLR Objects).

### 🟡 Capa 2 (Reglas de Negocio): `ERP.Application`
Esta capa define *qué* hace tu sistema. **Solo depende de `ERP.Domain`.**
*   **Qué contiene:** 
    *   Interfaces (`IEmpleadoRepository`, `IAuthService`). Nota que aquí defines la interfaz del repositorio, pero NO cómo se conecta a la base de datos.
    *   Casos de Uso o Servicios (`EmpleadoService`).
    *   DTOs (Data Transfer Objects).
    *   Validaciones (Ej: usando la librería `FluentValidation` para asegurar que el salario siempre sea mayor a 0).
*   **Patrón Avanzado (Opcional pero recomendado):** CQRS (Command Query Responsibility Segregation) usando la librería `MediatR`. Separas las operaciones que *cambian* datos (Commands: Crear, Actualizar, Borrar) de las que solo *leen* datos (Queries: ObtenerPorId, Listar).

### 🟠 Capa 3 (La Tecnología): `ERP.Infrastructure`
Aquí es donde el sistema "toca" el mundo real (Base de datos, Emails, Archivos). **Depende de `ERP.Application`.**
*   **Qué contiene:** 
    *   Tu `ApplicationDbContext` (Entity Framework Core).
    *   Las implementaciones reales de las interfaces (ej: `EmpleadoRepository` que implementa `IEmpleadoRepository`).
    *   Servicios externos (ej: `EmailSenderService` que implementa `IEmailSender` provisto por Application).
*   **Por qué separar esto:** Si mañana Microsoft depreca SQL Server y la empresa quiere usar MongoDB, **solo reescribes esta capa**. Tu dominio y tus reglas de negocio (Application) quedan intactos.

### 🔴 Capa 4 (La Entrada): `ERP.API` (Presentación)
Es la puerta de entrada a tu sistema. **Depende de `ERP.Application` y de `ERP.Infrastructure` (solo para inyección de dependencias en el `Program.cs`).**
*   **Qué contiene:**
    *   Controladores RESTful (`EmpleadosController`).
    *   Middlewares (interceptores de peticiones HTTP).
    *   Configuración de Swagger y JWT.
*   **Regla de Oro:** Los controladores deben ser "tontos". No deben tener lógica de negocio (nada de `if(salario > 0)`). Solo reciben la petición HTTP, llaman a `Application` y devuelven la respuesta HTTP (200 OK, 400 Bad Request, 404 Not Found).

---

## 💎 2. Requerimientos "Core" (Lo que te hará destacar)

1.  **Asincronía Total (Async/Await):** Ningún hilo de ejecución debe bloquearse. 
    *   *Malo:* `var emp = _context.Empleados.ToList();`
    *   *Profesional:* `var emp = await _context.Empleados.ToListAsync(cancellationToken);` (Puntos extra por pasar el `CancellationToken` para abortar consultas largas si el usuario cancela la petición).
2.  **Manejo Global de Excepciones (Middleware):** Nunca uses `try/catch` en todos tus controladores. Crea un *Global Exception Handling Middleware* que intercepte cualquier error, lo registre en un log y devuelva al cliente un JSON estandarizado (ProblemDetails format).
3.  **Seguridad Avanzada (JWT + Refresh Tokens):** Un JWT válido por 15 minutos, y un Refresh Token (guardado en la base de datos) para renovar la sesión de forma transparente sin que el usuario vuelva a poner su contraseña.
4.  **Uso Correcto de DTOs y AutoMapper:** El cliente jamás debe ver las propiedades internas (ej: la contraseña hasheada o el `RowVersion` de concurrencia). Todo entra y sale de la API a través de DTOs (`CrearEmpleadoDto`, `EmpleadoResponseDto`).
5.  **Soft Delete (Borrado Lógico):** A nivel empresarial, rara vez se usa `DELETE FROM Table` (Hard Delete). Se suele agregar un campo `bool IsDeleted` o `DateTime? DeletedAt`. Configura EF Core con un "Global Query Filter" para que cuando hagas `_context.Empleados.ToListAsync()`, automáticamente ignore los borrados lógicamente.

---

## ⚛️ 3. Frontend: Blazor WebAssembly (Consumidor)

El frontend también debe ser profesional. Usa **MudBlazor** para componentes ricos, pero enfócate en la arquitectura:

1.  **HttpInterceptor / DelegatingHandler:** Crea una clase que intercepte cada llamada HTTP saliente. Su tarea será inyectar automáticamente el header `Authorization: Bearer <token>`. Si la API devuelve un Error 401 (Token Expirado), este interceptor debe intentar usar el Refresh Token, y si falla, cerrar la sesión del usuario.
2.  **Manejo de Estado Complejo:** Evita llamar a la API cada vez que cambias de pestaña. Si cargas la lista de departamentos una vez, guárdala en memoria (State Container) a menos que necesites refrescarla explícitamente.
3.  **UI de Carga y Feedback:** Nunca dejes al usuario preguntándose si hizo clic o no. Usa "Skeleton loaders" (esqueletos de carga) o spinners mientras esperas la respuesta del servidor (`Task.Delay` te ayudará a probar esto localmente).

---

## 👨‍💼 4. Manual Anti-Entrevistas: Preguntas Técnicas .NET

Imprime esta sección y domínala. Estas son las preguntas "filtro" para puestos Semi-Senior/Junior Avanzado.

### Nivel 1: Conceptos Básicos pero Profundos
**Q1: ¿Cuál es la diferencia entre `IEnumerable<T>` e `IQueryable<T>`?**
*   **R:** `IEnumerable` trae **todos** los datos a la memoria de la aplicación (RAM) y luego filtra. `IQueryable` construye el árbol de expresiones SQL, envía el filtro a la Base de Datos (SQL Server), y solo trae de vuelta los registros que cumplen la condición. Para bases de datos siempre usamos `IQueryable` para no saturar la memoria.

**Q2: ¿Para qué sirve `.AsNoTracking()` en Entity Framework?**
*   **R:** EF Core tiene un rastreador de cambios (Change Tracker). Cuando consultas entidades, las vigila para saber si las modificas y luego guardarlas con `.SaveChanges()`. `.AsNoTracking()` desactiva esta vigilancia. Se usa en consultas de "solo lectura" (GETs), lo que hace que la consulta sea significativamente más rápida y use menos memoria.

### Nivel 2: Arquitectura y Rendimiento
**Q3: ¿Qué pasaría si inyectas el `DbContext` como `AddSingleton` en lugar de `AddScoped`?**
*   **R:** Sería un desastre y causaría un *memory leak* (fuga de memoria). El DbContext no está diseñado para ser seguro en múltiples hilos (thread-safe). Diferentes peticiones HTTP (usuarios) intentarían usar la misma conexión a la vez y la aplicación colapsaría con excepciones de concurrencia. Debe ser `Scoped` (uno por cada petición web).

**Q4: ¿Cómo manejas el problema N+1 en Entity Framework?**
*   **R:** El problema N+1 ocurre cuando de forma perezosa (Lazy Loading) consultas una lista (ej: 100 Categorías) y luego iteras sobre ellas para acceder a una propiedad hija (sus Productos), haciendo que EF ejecute 1 consulta inicial + 100 consultas separadas. Lo resuelvo usando `Eager Loading` explícito con `.Include(c => c.Productos)` para tener todo en un solo `JOIN` masivo a nivel de SQL.

### Nivel 3: Patrones y Limpieza
**Q5: Veo que usas el Patrón Repositorio y la Unidad de Trabajo (Unit of Work). Algunas personas dicen que Entity Framework ya es un Repositorio (DbSet) y Unidad de Trabajo (DbContext). ¿Por qué duplicarlo?**
*   **R:** Es cierto que EF implementa esos patrones, pero nosotros abstraemos EF detrás de nuestras propias interfaces por tres razones:
    1.  Testabilidad (Mocking): Podemos probar nuestro servicio (`IEmpleadoService`) sin necesidad de levantar una base de datos real.
    2.  Reglas unificadas: En nuestro repositorio genérico podemos forzar siempre el `AsNoTracking()` para lecturas, o forzar siempre filtros de Soft Delete.
    3.  Transaccionalidad limpia: Guardamos en memoria múltiples cosas de varios repositorios y commiteamos todo junto en un único `UnitOfWork.CommitAsync()`.

---

## ⌨️ 5. Pasos para la Acción (Comandos CLI)

Para empezar tu proyecto con esta arquitectura profesional, abre una terminal en una carpeta limpia (ej: `Desktop\.net\ErpApp`) y ejecuta estos comandos. *Literalmente puedes copiar y pegar esto.*

```powershell
# 1. Crear la Solución principal
dotnet new sln -n ErpSystem

# 2. Crear las Capas (Proyectos)
dotnet new classlib -n ErpSystem.Domain
dotnet new classlib -n ErpSystem.Application
dotnet new classlib -n ErpSystem.Infrastructure
dotnet new webapi -n ErpSystem.API

# 3. Añadir todos los proyectos a la Solución
dotnet sln add ErpSystem.Domain/ErpSystem.Domain.csproj
dotnet sln add ErpSystem.Application/ErpSystem.Application.csproj
dotnet sln add ErpSystem.Infrastructure/ErpSystem.Infrastructure.csproj
dotnet sln add ErpSystem.API/ErpSystem.API.csproj

# 4. Establecer las Dependencias Corectas (¡Muy Importante!)
# Application depende del Domain
cd ErpSystem.Application
dotnet add reference ../ErpSystem.Domain/ErpSystem.Domain.csproj

# Infrastructure depende de Application
cd ../ErpSystem.Infrastructure
dotnet add reference ../ErpSystem.Application/ErpSystem.Application.csproj

# API depende de Application e Infrastructure
cd ../ErpSystem.API
dotnet add reference ../ErpSystem.Application/ErpSystem.Application.csproj
dotnet add reference ../ErpSystem.Infrastructure/ErpSystem.Infrastructure.csproj

cd ..
```

Una vez que analices esto, ¡estás listo para empezar a modelar tus entidades en `ErpSystem.Domain` de la forma correcta!

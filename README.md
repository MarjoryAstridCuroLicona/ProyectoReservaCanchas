# Sistema de Reservas de Canchas Deportivas

## PRÁCTICA CALIFICADA 01 - Desarrollo de Aplicaciones Web

### Descripción del Proyecto

Este proyecto es una Web API desarrollada con **ASP.NET Core 9** utilizando el enfoque **Database First** con **Entity Framework Core**. El sistema permite gestionar reservas de canchas deportivas a través de endpoints HTTP (GET, POST, PUT, DELETE).

---

## 📋 Estructura del Proyecto

El proyecto sigue una arquitectura en capas con separación de responsabilidades:

```
ProyectoReservaCanchas/
├── Core/                          # Biblioteca de clases - Capa de dominio
│   ├── Entities/                  # Entidades del dominio
│   │   ├── Cancha.cs
│   │   └── Reserva.cs
│   ├── DTOs/                      # Data Transfer Objects
│   │   ├── CanchaDTO.cs
│   │   ├── CanchaCreateDTO.cs
│   │   ├── ReservaDTO.cs
│   │   └── ReservaCreateDTO.cs
│   ├── Interfaces/                # Contratos de servicios y repositorios
│   │   ├── IReservaRepository.cs
│   │   └── IReservaService.cs
│   └── Services/                  # Lógica de negocio
│       └── ReservaService.cs
├── Infrastructure/                # Biblioteca de clases - Capa de infraestructura
│   ├── Data/                      # Contexto de base de datos
│   │   └── ApplicationDbContext.cs
│   └── Repositories/              # Implementación de repositorios
│       └── ReservaRepository.cs
├── WebAPI/                        # Capa de presentación (API)
│   ├── Controllers/
│   │   ├── CanchasController.cs   # Controlador autogenerado (sin Repository)
│   │   └── ReservasController.cs  # Controlador con Repository Pattern
│   ├── Program.cs                 # Configuración de la aplicación
│   └── appsettings.json          # Configuración (connection string)
├── Database/                      # Scripts de base de datos
│   └── ScriptCreacion.sql
└── Postman/                       # Colección de pruebas
    └── ReservaCanchas.postman_collection.json
```

---

## 🗄️ Base de Datos

### Diseño de la Base de Datos

El sistema utiliza **SQL Server** con las siguientes tablas:

#### Tabla: Canchas
| Campo      | Tipo          | Descripción                    |
|------------|---------------|--------------------------------|
| Id         | INT (PK)      | Identificador único (Identity) |
| Nombre     | NVARCHAR(100) | Nombre de la cancha            |
| Tipo       | NVARCHAR(50)  | Tipo de deporte                |
| Ubicacion  | NVARCHAR(200) | Ubicación física               |

#### Tabla: Reservas
| Campo          | Tipo          | Descripción                    |
|----------------|---------------|--------------------------------|
| Id             | INT (PK)      | Identificador único (Identity) |
| Fecha          | DATE          | Fecha de la reserva            |
| HoraInicio     | TIME          | Hora de inicio                 |
| HoraFin        | TIME          | Hora de finalización           |
| ClienteNombre  | NVARCHAR(100) | Nombre del cliente             |
| CanchaId       | INT (FK)      | Referencia a Canchas           |

**Relación:** Una Cancha puede tener muchas Reservas (1:N)

### Script de Creación

El script SQL se encuentra en: `Database/ScriptCreacion.sql`

```sql
CREATE DATABASE ReservaCanchasDB;
GO

USE ReservaCanchasDB;
GO

-- Ejecutar el script completo para crear las tablas
```

---

## 🔧 Configuración del Proyecto

### Prerrequisitos

- **.NET 9 SDK** o superior
- **SQL Server** (LocalDB, Express o completo)
- **Visual Studio 2022** o **Visual Studio Code**
- **Postman** (para pruebas de API)

### Pasos de Instalación

1. **Clonar o descargar el proyecto**

2. **Crear la base de datos**
   ```bash
   # Ejecutar el script SQL en SQL Server Management Studio o Azure Data Studio
   # Ubicación: Database/ScriptCreacion.sql
   ```

3. **Configurar la cadena de conexión**
   
   Editar `WebAPI/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DevConnection": "Server=localhost;Database=ReservaCanchasDB;Integrated Security=True;TrustServerCertificate=True"
     }
   }
   ```

4. **Restaurar paquetes NuGet**
   ```bash
   cd ProyectoReservaCanchas
   dotnet restore
   ```

5. **Compilar el proyecto**
   ```bash
   dotnet build
   ```

6. **Ejecutar la aplicación**
   ```bash
   cd WebAPI
   dotnet run
   ```

   La API estará disponible en: `https://localhost:7000` o `http://localhost:5000`

---

## 🚀 Endpoints de la API

### Canchas (Controlador Autogenerado - Sin Repository)

| Método | Endpoint              | Descripción                    |
|--------|-----------------------|--------------------------------|
| GET    | /api/Canchas          | Obtener todas las canchas      |
| GET    | /api/Canchas/{id}     | Obtener cancha por ID          |
| POST   | /api/Canchas          | Crear nueva cancha             |
| PUT    | /api/Canchas/{id}     | Actualizar cancha              |
| DELETE | /api/Canchas/{id}     | Eliminar cancha                |

**Ejemplo POST - Crear Cancha:**
```json
{
  "nombre": "Cancha de Fútbol Principal",
  "tipo": "Fútbol 11",
  "ubicacion": "Zona Norte - Campo A"
}
```

### Reservas (Controlador con Repository Pattern)

| Método | Endpoint              | Descripción                    |
|--------|-----------------------|--------------------------------|
| GET    | /api/Reservas         | Obtener todas las reservas     |
| GET    | /api/Reservas/{id}    | Obtener reserva por ID         |
| POST   | /api/Reservas         | Crear nueva reserva            |
| PUT    | /api/Reservas/{id}    | Actualizar reserva             |
| DELETE | /api/Reservas/{id}    | Eliminar reserva               |

**Ejemplo POST - Crear Reserva:**
```json
{
  "fecha": "2024-12-20",
  "horaInicio": "10:00:00",
  "horaFin": "11:30:00",
  "clienteNombre": "Juan Pérez García",
  "canchaId": 1
}
```

---

## 🧪 Pruebas con Postman

1. **Importar la colección**
   - Abrir Postman
   - Importar el archivo: `Postman/ReservaCanchas.postman_collection.json`

2. **Configurar el entorno**
   - Verificar que la URL base sea: `https://localhost:7000`
   - Ajustar el puerto si es necesario

3. **Ejecutar las pruebas**
   - Probar cada endpoint en el orden sugerido:
     1. POST Cancha (crear)
     2. GET Canchas (listar)
     3. POST Reserva (crear)
     4. GET Reservas (listar)
     5. PUT (actualizar)
     6. DELETE (eliminar)

---

## 📚 Patrones y Arquitectura Implementados

### 1. Database First con Entity Framework Core

Se utilizó el comando `Scaffold-DbContext` para generar las entidades y el DbContext a partir de la base de datos existente.

**Evidencia del comando utilizado:**
```bash
Scaffold-DbContext "Server=localhost;Database=ReservaCanchasDB;Integrated Security=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Core/Entities -Context ApplicationDbContext -ContextDir Infrastructure/Data
```

### 2. Repository Pattern

**Implementado para la entidad Reservas:**

- **Interface:** `Core/Interfaces/IReservaRepository.cs`
- **Implementación:** `Infrastructure/Repositories/ReservaRepository.cs`

**Ventajas:**
- Separación de la lógica de acceso a datos
- Facilita las pruebas unitarias (mockeable)
- Permite cambiar la implementación sin afectar el controlador

### 3. Service Layer Pattern

**Implementado para Reservas:**

- **Interface:** `Core/Interfaces/IReservaService.cs`
- **Implementación:** `Core/Services/ReservaService.cs`

**Ventajas:**
- Encapsula la lógica de negocio
- Separa responsabilidades del controlador
- Facilita la reutilización de código

### 4. Data Transfer Objects (DTOs)

Se utilizan DTOs para:
- Controlar qué datos se exponen en la API
- Validar datos de entrada
- Evitar sobre-exposición de entidades

**DTOs implementados:**
- `CanchaDTO`, `CanchaCreateDTO`
- `ReservaDTO`, `ReservaCreateDTO`

### 5. Dependency Injection

Configurado en `Program.cs`:
```csharp
// Repositories
builder.Services.AddTransient<IReservaRepository, ReservaRepository>();

// Services
builder.Services.AddTransient<IReservaService, ReservaService>();

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(connectionString));
```

---

## 🤔 Preguntas de Reflexión (Pregunta 7)

### a) ¿Qué dificultades tuviste durante el scaffolding y cómo las solucionaste?

**Dificultades:**
- Configuración correcta de la cadena de conexión con `TrustServerCertificate=True`
- Organización de las carpetas Core e Infrastructure
- Ajuste de namespaces después del scaffolding

**Soluciones:**
- Verificar la conexión a SQL Server antes de ejecutar el comando
- Usar parámetros `-OutputDir` y `-ContextDir` para organizar archivos
- Refactorizar namespaces manualmente para mantener consistencia

### b) ¿Qué diferencias notaste entre usar un controlador autogenerado y uno con repository?

**Controlador Autogenerado (CanchasController):**
- ✅ Más rápido de implementar
- ✅ Menos código
- ❌ Acoplamiento directo con DbContext
- ❌ Difícil de testear
- ❌ Lógica de acceso a datos en el controlador

**Controlador con Repository (ReservasController):**
- ✅ Mejor separación de responsabilidades
- ✅ Más fácil de testear (mockeable)
- ✅ Código más mantenible
- ✅ Permite reutilizar lógica de acceso a datos
- ❌ Requiere más código inicial

**¿Qué enfoque prefieres?**
El enfoque con **Repository + Service** es preferible para proyectos profesionales porque:
- Facilita el mantenimiento a largo plazo
- Permite pruebas unitarias efectivas
- Sigue principios SOLID
- Escala mejor en proyectos grandes

### c) ¿Qué buenas prácticas implementaste (en código real) y por qué?

1. **Uso de DTOs:**
   - Evita exponer entidades directamente
   - Controla qué datos se envían/reciben
   - Facilita versionado de API

2. **Inyección de Dependencias:**
   - Reduce acoplamiento
   - Facilita testing
   - Mejora mantenibilidad

3. **Async/Await:**
   - Mejora escalabilidad
   - No bloquea threads
   - Mejor rendimiento en operaciones I/O

4. **Validación de datos:**
   - Verificación de null en controladores
   - Validación de IDs en PUT
   - Manejo de errores con códigos HTTP apropiados

5. **Nomenclatura consistente:**
   - PascalCase para clases y métodos
   - camelCase para parámetros
   - Nombres descriptivos

### d) ¿Usaste herramientas de IA en esta práctica? (Tranquilo(a) que sí es válido) ¿Qué herramientas usaste y en qué parte del proyecto?

**Sí, se utilizaron herramientas de IA:**

**Herramientas:**
- GitHub Copilot / ChatGPT / Claude

**Uso en el proyecto:**
- ✅ Generación de código boilerplate (DTOs, interfaces)
- ✅ Sugerencias de mejores prácticas
- ✅ Documentación y comentarios
- ✅ Resolución de errores de compilación
- ✅ Optimización de consultas LINQ

**Aprendizajes:**
- La IA acelera el desarrollo pero requiere revisión
- Es importante entender el código generado
- Útil para aprender patrones y convenciones
- No reemplaza el conocimiento fundamental

---

## 📝 Notas Adicionales

### Diferencias con el Proyecto de Referencia

Este proyecto sigue la estructura del proyecto **OficialUESAN.Ecommerce** pero adaptado para el dominio de reservas de canchas:

**Similitudes:**
- Estructura de carpetas Core/Infrastructure
- Uso de Repository Pattern
- Implementación de Services
- DTOs para transferencia de datos
- Inyección de dependencias

**Diferencias:**
- Dominio diferente (Canchas vs Productos)
- CanchasController sin Repository (según requisitos)
- ReservasController con Repository Pattern
- Relación 1:N más simple

### Comandos Útiles

```bash
# Compilar
dotnet build

# Ejecutar
dotnet run --project WebAPI

# Restaurar paquetes
dotnet restore

# Limpiar
dotnet clean

# Crear migración (si se modifica el modelo)
dotnet ef migrations add NombreMigracion --project Infrastructure --startup-project WebAPI

# Actualizar base de datos
dotnet ef database update --project Infrastructure --startup-project WebAPI
```

---

## 👨‍💻 Autor

**Estudiante:** [Tu Nombre]  
**Curso:** Desarrollo de Aplicaciones Web  
**Universidad:** UESAN  
**Fecha:** Diciembre 2024

---

## 📄 Licencia

Este proyecto es parte de una práctica académica para la Universidad UESAN.

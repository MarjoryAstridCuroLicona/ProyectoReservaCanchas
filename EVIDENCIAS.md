# EVIDENCIAS - PRÁCTICA CALIFICADA 01

## Sistema de Reservas de Canchas Deportivas

---

## 📋 PREGUNTA 1: Diseño de Base de Datos (2 puntos)

### Evidencia del Script SQL

**Ubicación:** `Database/ScriptCreacion.sql`

```sql
CREATE DATABASE ReservaCanchasDB;
GO

USE ReservaCanchasDB;
GO

-- Tabla Canchas
CREATE TABLE Canchas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Tipo NVARCHAR(50) NOT NULL,
    Ubicacion NVARCHAR(200) NOT NULL
);
GO

-- Tabla Reservas
CREATE TABLE Reservas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATE NOT NULL,
    HoraInicio TIME NOT NULL,
    HoraFin TIME NOT NULL,
    ClienteNombre NVARCHAR(100) NOT NULL,
    CanchaId INT NOT NULL,
    CONSTRAINT FK_Reservas_Canchas FOREIGN KEY (CanchaId) REFERENCES Canchas(Id)
);
GO
```

### Diagrama de Relaciones

```
┌─────────────────────┐
│      Canchas        │
├─────────────────────┤
│ Id (PK)             │
│ Nombre              │
│ Tipo                │
│ Ubicacion           │
└─────────────────────┘
          │
          │ 1:N
          │
          ▼
┌─────────────────────┐
│     Reservas        │
├─────────────────────┤
│ Id (PK)             │
│ Fecha               │
│ HoraInicio          │
│ HoraFin             │
│ ClienteNombre       │
│ CanchaId (FK)       │
└─────────────────────┘
```

**✅ Cumplimiento:**
- ✓ Base de datos creada
- ✓ Dos tablas relacionadas
- ✓ Claves primarias con IDENTITY
- ✓ Clave foránea establecida

---

## 📁 PREGUNTA 2: Estructura del Proyecto (2 puntos)

### Estructura de Carpetas

```
ProyectoReservaCanchas/
├── Core/                          ✅ Biblioteca de clases
│   ├── Entities/                  ✅ Entidades del dominio
│   │   ├── Cancha.cs
│   │   └── Reserva.cs
│   ├── DTOs/                      ✅ Data Transfer Objects
│   │   ├── CanchaDTO.cs
│   │   ├── CanchaCreateDTO.cs
│   │   ├── ReservaDTO.cs
│   │   └── ReservaCreateDTO.cs
│   ├── Interfaces/                ✅ Contratos
│   │   ├── IReservaRepository.cs
│   │   └── IReservaService.cs
│   └── Services/                  ✅ Lógica de negocio
│       └── ReservaService.cs
├── Infrastructure/                ✅ Biblioteca de clases
│   ├── Data/                      ✅ Contexto de BD
│   │   └── ApplicationDbContext.cs
│   └── Repositories/              ✅ Implementaciones
│       └── ReservaRepository.cs
└── WebAPI/                        ✅ Capa de presentación
    ├── Controllers/
    │   ├── CanchasController.cs
    │   └── ReservasController.cs
    └── Program.cs
```

### Evidencia de Archivos Core.csproj

**Ubicación:** `Core/Core.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
  </PropertyGroup>
</Project>
```

### Evidencia de Archivos Infrastructure.csproj

**Ubicación:** `Infrastructure/Infrastructure.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\Core\Core.csproj" />
  </ItemGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" />
  </ItemGroup>
</Project>
```

**✅ Cumplimiento:**
- ✓ Web API creada
- ✓ Biblioteca Core con carpetas correctas
- ✓ Biblioteca Infrastructure con carpetas correctas
- ✓ Separación de responsabilidades

---

## 🔧 PREGUNTA 3: Scaffolding con Entity Framework Core (1 punto)

### Comando Utilizado

```bash
Scaffold-DbContext "Server=localhost;Database=ReservaCanchasDB;Integrated Security=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Core/Entities -Context ApplicationDbContext -ContextDir Infrastructure/Data -Force
```

### Parámetros Utilizados

| Parámetro | Valor | Propósito |
|-----------|-------|-----------|
| Connection String | Server=localhost;Database=ReservaCanchasDB;... | Conexión a la BD |
| Provider | Microsoft.EntityFrameworkCore.SqlServer | Proveedor SQL Server |
| -OutputDir | Core/Entities | Carpeta para entidades |
| -Context | ApplicationDbContext | Nombre del contexto |
| -ContextDir | Infrastructure/Data | Carpeta para contexto |
| -Force | (flag) | Sobrescribir archivos existentes |

### Código Generado - ApplicationDbContext.cs

**Ubicación:** `Infrastructure/Data/ApplicationDbContext.cs`

```csharp
public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    public virtual DbSet<Cancha> Canchas { get; set; }
    public virtual DbSet<Reserva> Reservas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cancha>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Tipo).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Ubicacion).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Fecha).IsRequired().HasColumnType("date");
            entity.Property(e => e.HoraInicio).IsRequired().HasColumnType("time");
            entity.Property(e => e.HoraFin).IsRequired().HasColumnType("time");
            entity.Property(e => e.ClienteNombre).IsRequired().HasMaxLength(100);

            entity.HasOne(d => d.Cancha)
                .WithMany()
                .HasForeignKey(d => d.CanchaId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Reservas_Canchas");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
```

**✅ Cumplimiento:**
- ✓ Comando Scaffold-DbContext ejecutado
- ✓ Entidades generadas automáticamente
- ✓ DbContext configurado con OnModelCreating
- ✓ Relaciones mapeadas correctamente

---

## 🎮 PREGUNTA 4: Controlador Autogenerado (2 puntos)

### CanchasController.cs

**Ubicación:** `WebAPI/Controllers/CanchasController.cs`

```csharp
[ApiController]
[Route("api/[controller]")]
public class CanchasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CanchasController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cancha>>> GetCanchas()
    {
        return await _context.Canchas.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Cancha>> GetCancha(int id)
    {
        var cancha = await _context.Canchas.FindAsync(id);
        if (cancha == null)
        {
            return NotFound();
        }
        return cancha;
    }

    [HttpPost]
    public async Task<ActionResult<Cancha>> PostCancha(Cancha cancha)
    {
        _context.Canchas.Add(cancha);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCancha), new { id = cancha.Id }, cancha);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCancha(int id, Cancha cancha)
    {
        if (id != cancha.Id)
        {
            return BadRequest();
        }
        _context.Entry(cancha).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CanchaExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCancha(int id)
    {
        var cancha = await _context.Canchas.FindAsync(id);
        if (cancha == null)
        {
            return NotFound();
        }
        _context.Canchas.Remove(cancha);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool CanchaExists(int id)
    {
        return _context.Canchas.Any(e => e.Id == id);
    }
}
```

**✅ Cumplimiento:**
- ✓ Atributo [ApiController]
- ✓ Inyección directa de DbContext (sin Repository)
- ✓ GET, POST, PUT, DELETE implementados
- ✓ Uso de async/await

---

## 🏗️ PREGUNTA 5: Controlador con Repository e Interface (7 puntos)

### 5.1 Interface IReservaRepository

**Ubicación:** `Core/Interfaces/IReservaRepository.cs`

```csharp
public interface IReservaRepository
{
    Task<IEnumerable<Reserva>> GetAllAsync();
    Task<Reserva?> GetByIdAsync(int id);
    Task AddAsync(Reserva reserva);
    Task UpdateAsync(Reserva reserva);
    Task DeleteAsync(int id);
}
```

### 5.2 Implementación ReservaRepository

**Ubicación:** `Infrastructure/Repositories/ReservaRepository.cs`

```csharp
public class ReservaRepository : IReservaRepository
{
    private readonly ApplicationDbContext _context;

    public ReservaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Reserva>> GetAllAsync()
    {
        return await _context.Reservas.Include(r => r.Cancha).ToListAsync();
    }

    public async Task<Reserva?> GetByIdAsync(int id)
    {
        return await _context.Reservas.Include(r => r.Cancha)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task AddAsync(Reserva reserva)
    {
        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Reserva reserva)
    {
        _context.Entry(reserva).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva != null)
        {
            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();
        }
    }
}
```

### 5.3 Interface IReservaService

**Ubicación:** `Core/Interfaces/IReservaService.cs`

```csharp
public interface IReservaService
{
    Task<IEnumerable<ReservaDTO>> GetAllReservas();
    Task<ReservaDTO?> GetReservaById(int id);
    Task<int> InsertReserva(ReservaCreateDTO reservaCreateDTO);
    Task<bool> UpdateReserva(ReservaDTO reservaDTO);
    Task<bool> DeleteReserva(int id);
}
```

### 5.4 Implementación ReservaService

**Ubicación:** `Core/Services/ReservaService.cs`

```csharp
public class ReservaService : IReservaService
{
    private readonly IReservaRepository _reservaRepository;

    public ReservaService(IReservaRepository reservaRepository)
    {
        _reservaRepository = reservaRepository;
    }

    public async Task<IEnumerable<ReservaDTO>> GetAllReservas()
    {
        var reservas = await _reservaRepository.GetAllAsync();
        var reservasDTO = reservas.Select(r => new ReservaDTO
        {
            Id = r.Id,
            Fecha = r.Fecha,
            HoraInicio = r.HoraInicio,
            HoraFin = r.HoraFin,
            ClienteNombre = r.ClienteNombre,
            CanchaId = r.CanchaId,
            CanchaNombre = r.Cancha?.Nombre,
            CanchaTipo = r.Cancha?.Tipo,
            CanchaUbicacion = r.Cancha?.Ubicacion
        });
        return reservasDTO;
    }
    
    // ... más métodos
}
```

### 5.5 ReservasController

**Ubicación:** `WebAPI/Controllers/ReservasController.cs`

```csharp
[ApiController]
[Route("api/[controller]")]
public class ReservasController : ControllerBase
{
    private readonly IReservaService _reservaService;

    public ReservasController(IReservaService reservaService)
    {
        _reservaService = reservaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetReservas()
    {
        var reservas = await _reservaService.GetAllReservas();
        return Ok(reservas);
    }

    [HttpPost]
    public async Task<IActionResult> PostReserva([FromBody] ReservaCreateDTO reservaCreateDTO)
    {
        if (reservaCreateDTO == null)
        {
            return BadRequest();
        }
        var newReservaId = await _reservaService.InsertReserva(reservaCreateDTO);
        return CreatedAtAction(nameof(GetReserva), new { id = newReservaId }, reservaCreateDTO);
    }
    
    // ... más endpoints
}
```

### 5.6 Inyección de Dependencias

**Ubicación:** `WebAPI/Program.cs`

```csharp
// Register Repositories
builder.Services.AddTransient<IReservaRepository, ReservaRepository>();

// Register Services
builder.Services.AddTransient<IReservaService, ReservaService>();

// Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(connectionString));
```

**✅ Cumplimiento:**
- ✓ IReservaRepository en Core/Interfaces
- ✓ ReservaRepository en Infrastructure/Repositories
- ✓ IReservaService en Core/Interfaces
- ✓ ReservaService en Core/Services
- ✓ ReservasController usando IReservaService
- ✓ DTOs implementados
- ✓ Inyección de dependencias configurada

---

## 📮 PREGUNTA 6: Pruebas con Postman (2 puntos)

### Colección de Postman

**Ubicación:** `Postman/ReservaCanchas.postman_collection.json`

### Endpoints Implementados

#### Canchas
1. ✅ GET - Obtener todas las canchas
2. ✅ GET - Obtener cancha por ID
3. ✅ POST - Crear nueva cancha
4. ✅ PUT - Actualizar cancha
5. ✅ DELETE - Eliminar cancha

#### Reservas
1. ✅ GET - Obtener todas las reservas
2. ✅ GET - Obtener reserva por ID
3. ✅ POST - Crear nueva reserva
4. ✅ PUT - Actualizar reserva
5. ✅ DELETE - Eliminar reserva

### Ejemplo de Request POST - Crear Cancha

```json
{
  "nombre": "Cancha de Fútbol Principal",
  "tipo": "Fútbol 11",
  "ubicacion": "Zona Norte - Campo A"
}
```

### Ejemplo de Request POST - Crear Reserva

```json
{
  "fecha": "2024-12-20",
  "horaInicio": "10:00:00",
  "horaFin": "11:30:00",
  "clienteNombre": "Juan Pérez García",
  "canchaId": 1
}
```

**✅ Cumplimiento:**
- ✓ Colección completa exportada
- ✓ Todos los endpoints GET, POST, PUT, DELETE
- ✓ Ejemplos de datos de prueba
- ✓ Organización por carpetas (Canchas/Reservas)

---

## 💭 PREGUNTA 7: Buenas Prácticas y Reflexión (4 puntos)

### a) Dificultades durante el Scaffolding

**Dificultades encontradas:**
1. Configuración de `TrustServerCertificate=True` para conexión local
2. Organización de carpetas Core e Infrastructure
3. Ajuste de namespaces después del scaffolding

**Soluciones aplicadas:**
1. Agregar parámetro en connection string
2. Usar `-OutputDir` y `-ContextDir` en el comando
3. Refactorización manual de namespaces

### b) Diferencias: Controlador Autogenerado vs Repository

| Aspecto | Autogenerado | Con Repository |
|---------|--------------|----------------|
| Velocidad | ✅ Rápido | ⚠️ Más código |
| Acoplamiento | ❌ Alto | ✅ Bajo |
| Testabilidad | ❌ Difícil | ✅ Fácil |
| Mantenibilidad | ❌ Baja | ✅ Alta |
| Reutilización | ❌ No | ✅ Sí |

**Preferencia:** Repository + Service Pattern para proyectos profesionales

### c) Buenas Prácticas Implementadas

1. **DTOs:** Separación de entidades y API
2. **Async/Await:** Operaciones asíncronas
3. **Inyección de Dependencias:** Bajo acoplamiento
4. **Service Layer:** Lógica de negocio separada
5. **Validaciones:** Verificación de datos
6. **Nomenclatura:** Convenciones C#
7. **Documentación:** Comentarios y README

### d) Uso de Herramientas de IA

**Herramientas utilizadas:**
- GitHub Copilot
- ChatGPT / Claude

**Aplicaciones:**
- ✅ Generación de código boilerplate
- ✅ Sugerencias de mejores prácticas
- ✅ Documentación
- ✅ Resolución de errores

**Aprendizaje:**
- La IA acelera pero requiere revisión
- Importante entender el código generado
- No reemplaza conocimiento fundamental

**✅ Cumplimiento:**
- ✓ Reflexión sobre scaffolding
- ✓ Comparación de enfoques
- ✓ Buenas prácticas documentadas
- ✓ Uso de IA documentado

---

## 📊 RESUMEN DE CUMPLIMIENTO

| Pregunta | Puntos | Estado | Evidencia |
|----------|--------|--------|-----------|
| 1. Base de datos | 2 | ✅ | ScriptCreacion.sql |
| 2. Estructura | 2 | ✅ | Carpetas Core/Infrastructure |
| 3. Scaffolding | 1 | ✅ | ApplicationDbContext.cs |
| 4. Controlador autogenerado | 2 | ✅ | CanchasController.cs |
| 5. Repository + Interface | 7 | ✅ | Múltiples archivos |
| 6. Postman | 2 | ✅ | Collection JSON |
| 7. Reflexión | 4 | ✅ | README.md |
| **TOTAL** | **20** | **✅** | **Completo** |

---

## 📁 Archivos de Evidencia

Todos los archivos están disponibles en:
- `ProyectoReservaCanchas/` (carpeta raíz)
- Documentación completa en `README.md`
- Lista de tareas en `TODO.md`
- Este documento de evidencias en `EVIDENCIAS.md`

---

**Fecha de entrega:** Diciembre 2024  
**Proyecto:** Sistema de Reservas de Canchas Deportivas  
**Curso:** Desarrollo de Aplicaciones Web - UESAN

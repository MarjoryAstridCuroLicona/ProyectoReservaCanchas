# 📚 GUÍA COMPLETA PARA FUTURAS PRÁCTICAS CALIFICADAS

## 🎯 Cómo Usar Esta Guía

Esta guía documenta **TODO** el proceso que seguimos para crear el Sistema de Reservas de Canchas. Úsala como referencia para tu PC del viernes o cualquier práctica similar.

---

## 📝 RESUMEN DE LO QUE HICIMOS

### Día 1 y 2: Creación del Proyecto Completo

1. ✅ Analizamos las imágenes con los requisitos del profesor
2. ✅ Revisamos el proyecto de referencia: `C:\Users\Marjory Astrid\source\repos\OficialUESAN.Ecommerce`
3. ✅ Creamos la estructura completa del proyecto
4. ✅ Implementamos todos los patrones requeridos
5. ✅ Configuramos puerto 5231 con HTTP (como el proyecto de referencia)
6. ✅ Agregamos datos de prueba a la base de datos

---

## 🗂️ ESTRUCTURA FINAL DEL PROYECTO

```
ProyectoReservaCanchas/
├── Core/                                    # Biblioteca de clases
│   ├── Entities/
│   │   ├── Cancha.cs
│   │   └── Reserva.cs
│   ├── DTOs/
│   │   ├── CanchaDTO.cs
│   │   ├── CanchaCreateDTO.cs
│   │   ├── ReservaDTO.cs
│   │   └── ReservaCreateDTO.cs
│   ├── Interfaces/
│   │   ├── IReservaRepository.cs
│   │   └── IReservaService.cs
│   └── Services/
│       └── ReservaService.cs
├── Infrastructure/                          # Biblioteca de clases
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   └── Repositories/
│       └── ReservaRepository.cs
├── WebAPI/                                  # Proyecto API
│   ├── Controllers/
│   │   ├── CanchasController.cs           # SIN Repository
│   │   └── ReservasController.cs          # CON Repository
│   ├── Properties/
│   │   └── launchSettings.json            # Puerto 5231, HTTP
│   ├── Program.cs                         # Inyección de dependencias
│   └── appsettings.json                   # Connection string
├── Database/
│   ├── ScriptCreacion.sql                 # BD + tablas + datos
│   └── InsertarDatosPrueba.sql           # Solo datos
├── Postman/
│   └── ReservaCanchas.postman_collection.json
└── Documentación/
    ├── README.md
    ├── EVIDENCIAS.md
    ├── TODO.md
    ├── INSTRUCCIONES_RAPIDAS.md
    └── GUIA_PARA_FUTURAS_PC.md           # ← Este archivo
```

---

## 🔑 PUNTOS CLAVE QUE DEBES RECORDAR

### 1. Configuración del Puerto (MUY IMPORTANTE)
```json
// WebAPI/Properties/launchSettings.json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5231",  // ← Puerto 5231
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

**⚠️ SIEMPRE usar puerto 5231 y solo HTTP (como el proyecto de referencia)**

### 2. Datos de Prueba (CRÍTICO)
```sql
-- SIEMPRE incluir datos de prueba en el script SQL
INSERT INTO Canchas (Nombre, Tipo, Ubicacion) VALUES
('Cancha 1', 'Fútbol', 'Zona A'),
('Cancha 2', 'Básquetbol', 'Zona B');

INSERT INTO Reservas (Fecha, HoraInicio, HoraFin, ClienteNombre, CanchaId) VALUES
('2024-12-20', '10:00:00', '11:00:00', 'Juan Pérez', 1);
```

**⚠️ Sin datos de prueba, los endpoints GET retornan vacío**

### 3. Dos Tipos de Controladores

**A) Controlador SIN Repository (Autogenerado):**
```csharp
// CanchasController.cs
public class CanchasController : ControllerBase
{
    private readonly ApplicationDbContext _context;  // ← Usa DbContext directo
    
    public CanchasController(ApplicationDbContext context)
    {
        _context = context;
    }
}
```

**B) Controlador CON Repository Pattern:**
```csharp
// ReservasController.cs
public class ReservasController : ControllerBase
{
    private readonly IReservaService _service;  // ← Usa Service
    
    public ReservasController(IReservaService service)
    {
        _service = service;
    }
}
```

### 4. Inyección de Dependencias
```csharp
// Program.cs
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(connectionString));

builder.Services.AddTransient<IReservaRepository, ReservaRepository>();
builder.Services.AddTransient<IReservaService, ReservaService>();
```

---

## 📋 CHECKLIST PARA TU PC DEL VIERNES

### Antes de Empezar
- [ ] Leer TODAS las instrucciones del profesor
- [ ] Revisar el proyecto de referencia
- [ ] Identificar las tablas de la base de datos
- [ ] Identificar qué controlador va con/sin Repository

### Durante el Desarrollo
- [ ] Crear script SQL con datos de prueba
- [ ] Crear estructura de carpetas (Core, Infrastructure, WebAPI)
- [ ] Crear entidades
- [ ] Crear DTOs (DTO y CreateDTO)
- [ ] Crear DbContext
- [ ] Crear Repository + Interface
- [ ] Crear Service + Interface
- [ ] Crear controladores
- [ ] Configurar Program.cs (inyección de dependencias)
- [ ] Configurar puerto 5231 en launchSettings.json
- [ ] Crear colección de Postman

### Antes de Entregar
- [ ] Ejecutar script SQL y verificar datos
- [ ] Compilar proyecto sin errores
- [ ] Probar TODOS los endpoints en Postman
- [ ] Verificar que GET retorna datos (no vacío)
- [ ] Completar documentación (README, EVIDENCIAS)
- [ ] Revisar que el puerto sea 5231 con HTTP

---

## 🚀 PROCESO PASO A PASO

### PASO 1: Base de Datos (10 min)

1. Crear `Database/ScriptCreacion.sql`
2. Incluir:
   - CREATE DATABASE
   - CREATE TABLE (con claves primarias y foráneas)
   - INSERT de datos de prueba (mínimo 5-10 registros)
3. Ejecutar en SQL Server Management Studio

### PASO 2: Entidades (5 min)

1. Crear `Core/Entities/EntidadPrincipal.cs`
2. Crear `Core/Entities/EntidadRelacionada.cs`
3. Incluir propiedades de navegación

### PASO 3: DTOs (10 min)

1. Crear `Core/DTOs/EntidadDTO.cs` (para lectura)
2. Crear `Core/DTOs/EntidadCreateDTO.cs` (para creación)
3. Repetir para cada entidad

### PASO 4: DbContext (10 min)

1. Crear `Infrastructure/Data/ApplicationDbContext.cs`
2. Configurar DbSet para cada entidad
3. Configurar OnModelCreating con restricciones

### PASO 5: Repository Pattern (15 min)

1. Crear `Core/Interfaces/IEntidadRepository.cs`
2. Crear `Infrastructure/Repositories/EntidadRepository.cs`
3. Implementar métodos: GetAll, GetById, Add, Update, Delete

### PASO 6: Service Layer (15 min)

1. Crear `Core/Interfaces/IEntidadService.cs`
2. Crear `Core/Services/EntidadService.cs`
3. Implementar lógica de negocio y mapeo a DTOs

### PASO 7: Controladores (20 min)

1. Crear controlador SIN Repository (usa DbContext directo)
2. Crear controlador CON Repository (usa Service)
3. Implementar todos los endpoints (GET, POST, PUT, DELETE)

### PASO 8: Configuración (10 min)

1. Configurar `Program.cs` con inyección de dependencias
2. Configurar `appsettings.json` con connection string
3. Configurar `launchSettings.json` con puerto 5231

### PASO 9: Postman (10 min)

1. Crear colección con todos los endpoints
2. Agregar ejemplos de datos en requests
3. Exportar como JSON

### PASO 10: Documentación (15 min)

1. Crear README.md con estructura completa
2. Crear EVIDENCIAS.md con código fuente
3. Responder preguntas de reflexión

**TIEMPO TOTAL: ~2 horas**

---

## 💡 CONSEJOS IMPORTANTES

### Durante el Examen:

1. **Lee TODO primero** - No empieces sin entender completamente
2. **Sigue el proyecto de referencia** - Copia la estructura exacta
3. **Datos de prueba SIEMPRE** - Inserta datos en el script SQL
4. **Puerto 5231 + HTTP** - Como el proyecto de referencia
5. **Prueba cada endpoint** - Antes de entregar

### Errores Comunes a Evitar:

❌ Olvidar datos de prueba → GET retorna vacío  
❌ Usar puerto diferente → No coincide con referencia  
❌ No incluir DTOs → Falta patrón requerido  
❌ Olvidar inyección de dependencias → Errores en runtime  
❌ No probar con Postman → Entregar sin verificar  

---

## ⚠️ ERRORES QUE ENCONTRAMOS HOY Y CÓMO EVITARLOS

### 🔴 ERROR 1: Violación de Restricción de Clave Foránea al DELETE

**Síntoma:**
```
Error 547: The DELETE statement conflicted with the REFERENCE constraint 
'FK_Reservas_Canchas'
```

**Causa:**
- Intentamos eliminar una Cancha que tiene Reservas asociadas
- La restricción de clave foránea estaba en `RESTRICT` (no permite eliminar)

**Solución Aplicada:**

1. **En el DbContext:**
```csharp
// Infrastructure/Data/ApplicationDbContext.cs
entity.HasOne(d => d.Cancha)
    .WithMany()
    .HasForeignKey(d => d.CanchaId)
    .OnDelete(DeleteBehavior.Cascade)  // ← Cambiar de Restrict a Cascade
    .HasConstraintName("FK_Reservas_Canchas");
```

2. **En el Script SQL:**
```sql
-- Database/ScriptCreacion.sql
CREATE TABLE Reservas (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    -- ... otros campos
    CanchaId INT NOT NULL,
    CONSTRAINT FK_Reservas_Canchas FOREIGN KEY (CanchaId) 
        REFERENCES Canchas(Id) 
        ON DELETE CASCADE  -- ← IMPORTANTE: Agregar esto
);
```

**Cómo Evitarlo:**
- ✅ SIEMPRE usar `ON DELETE CASCADE` en relaciones padre-hijo
- ✅ Configurar `DeleteBehavior.Cascade` en el DbContext
- ✅ Si cambias el código, debes recrear la base de datos

---

### 🔴 ERROR 2: Violación de Restricción de Clave Foránea al INSERT

**Síntoma:**
```
SqlException: Instrucción INSERT en conflicto con la restricción FOREIGN KEY 
'FK_Reservas_Canchas'. El conflicto ha aparecido en la base de datos 
'ReservaCanchasDB', tabla 'dbo.Canchas', column 'Id'.
```

**Causa:**
- Intentamos crear una Reserva con un `CanchaId` que no existe
- Por ejemplo: `"canchaId": 10` cuando solo existen canchas del 1 al 6

**Solución:**
- Usar solo IDs válidos que existan en la tabla Canchas
- Verificar primero qué canchas existen con GET

**Ejemplo Correcto en Postman:**
```json
{
  "fecha": "2024-12-25T00:00:00",
  "horaInicio": "10:00:00",
  "horaFin": "11:30:00",
  "clienteNombre": "Juan Pérez García",
  "canchaId": 1  // ← Debe ser un ID que EXISTA (1-6)
}
```

**Cómo Evitarlo:**
- ✅ Insertar datos de prueba en el script SQL
- ✅ Verificar con GET qué IDs existen antes de hacer POST
- ✅ En Postman, usar IDs válidos en los ejemplos
- ✅ Documentar el rango de IDs válidos en la colección

---

### 🔴 ERROR 3: 404 Not Found en Todos los Endpoints

**Síntoma:**
- Todos los endpoints retornan 404
- La API parece estar corriendo pero no responde

**Causas Posibles:**
1. La API no está ejecutándose
2. El puerto es incorrecto
3. La ruta del endpoint es incorrecta

**Solución:**

1. **Verificar que la API esté corriendo:**
```bash
cd ProyectoReservaCanchas/WebAPI
dotnet run

# Deberías ver:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: http://localhost:5231
```

2. **Verificar el puerto en launchSettings.json:**
```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:5231"  // ← Debe ser 5231
    }
  }
}
```

3. **Verificar la URL en Postman:**
```
http://localhost:5231/api/Canchas  // ← Correcto
http://localhost:5000/api/Canchas  // ← Incorrecto (puerto diferente)
```

**Cómo Evitarlo:**
- ✅ Siempre verificar que la API esté corriendo antes de probar
- ✅ Usar puerto 5231 consistentemente
- ✅ Actualizar la colección de Postman con el puerto correcto

---

### 🔴 ERROR 4: Base de Datos No Actualizada Después de Cambios

**Síntoma:**
- Cambias el código (ej: agregar CASCADE)
- Reinicias la API
- El error persiste

**Causa:**
- Los cambios en el código NO actualizan automáticamente la base de datos
- La restricción antigua sigue en la BD

**Solución:**
1. Recrear la base de datos ejecutando `RecreateDatabase.sql`
2. O modificar la restricción directamente en SQL:

```sql
-- Eliminar restricción antigua
ALTER TABLE Reservas
DROP CONSTRAINT FK_Reservas_Canchas;

-- Crear restricción nueva con CASCADE
ALTER TABLE Reservas
ADD CONSTRAINT FK_Reservas_Canchas 
FOREIGN KEY (CanchaId) REFERENCES Canchas(Id) 
ON DELETE CASCADE;
```

**Cómo Evitarlo:**
- ✅ Después de cambios en DbContext, recrear la BD
- ✅ Usar migraciones de EF Core (opcional, más avanzado)
- ✅ Tener un script `RecreateDatabase.sql` listo

---

### 🔴 ERROR 5: Formato Incorrecto de Datos en Postman

**Síntoma:**
- Error de deserialización
- Campos null cuando no deberían serlo

**Causa:**
- Formato de fecha/hora incorrecto
- Nombres de propiedades en minúsculas vs PascalCase

**Formato Correcto:**
```json
{
  "fecha": "2024-12-25T00:00:00",      // ← DateTime con formato ISO
  "horaInicio": "10:00:00",            // ← TimeSpan como string
  "horaFin": "11:30:00",               // ← TimeSpan como string
  "clienteNombre": "Juan Pérez",       // ← String normal
  "canchaId": 1                        // ← Int
}
```

**Formato Incorrecto:**
```json
{
  "fecha": "2024-12-25",               // ❌ Falta hora
  "horaInicio": "10:00",               // ❌ Falta segundos
  "horaFin": "11:30",                  // ❌ Falta segundos
  "clientenombre": "Juan Pérez",       // ❌ Minúsculas
  "canchaid": "1"                      // ❌ String en vez de int
}
```

**Cómo Evitarlo:**
- ✅ Usar formato ISO para DateTime: `"2024-12-25T00:00:00"`
- ✅ Usar formato completo para TimeSpan: `"10:00:00"`
- ✅ Respetar PascalCase en nombres de propiedades
- ✅ Probar primero con Swagger para ver el formato esperado

---

## 📋 CHECKLIST DE VERIFICACIÓN ANTES DE ENTREGAR

### Base de Datos
- [ ] Script SQL ejecutado correctamente
- [ ] Datos de prueba insertados (mínimo 5-10 registros)
- [ ] Restricciones de clave foránea con `ON DELETE CASCADE`
- [ ] Verificado con `SELECT * FROM Tabla` que hay datos

### Código
- [ ] DbContext configurado con `DeleteBehavior.Cascade`
- [ ] Inyección de dependencias en Program.cs
- [ ] Puerto 5231 en launchSettings.json
- [ ] Connection string correcto en appsettings.json
- [ ] Proyecto compila sin errores

### Endpoints
- [ ] GET retorna datos (no vacío)
- [ ] POST funciona con datos válidos
- [ ] PUT actualiza correctamente
- [ ] DELETE elimina sin errores de clave foránea
- [ ] Todos probados en Postman

### Postman
- [ ] Colección con todos los endpoints
- [ ] Ejemplos con datos válidos
- [ ] IDs válidos en los ejemplos
- [ ] Formato correcto de fecha/hora
- [ ] Puerto correcto (5231)

### Documentación
- [ ] README.md completo
- [ ] EVIDENCIAS.md con código
- [ ] Preguntas de reflexión respondidas
- [ ] Scripts SQL incluidos

---

## 💡 TIPS FINALES PARA EL VIERNES

### Antes de Empezar:
1. 📖 Lee TODAS las instrucciones primero
2. 🔍 Identifica las diferencias con este proyecto
3. 📝 Anota los nombres de tablas y campos
4. ⏰ Calcula el tiempo disponible

### Durante el Desarrollo:
1. ✅ Sigue el orden recomendado (BD → Entidades → DTOs → etc.)
2. 🧪 Prueba cada componente antes de continuar
3. 💾 Guarda frecuentemente
4. 📊 Verifica que hay datos en la BD

### Antes de Entregar:
1. 🔄 Reinicia la API
2. 🧪 Prueba TODOS los endpoints
3. 📸 Toma capturas de Postman
4. 📝 Revisa la documentación
5. ✅ Verifica el checklist completo

---

## 🎯 RECORDATORIO IMPORTANTE

**Los errores que encontramos hoy fueron:**
1. ❌ Falta de `ON DELETE CASCADE` → Solucionado
2. ❌ IDs inválidos en Postman → Solucionado
3. ❌ BD no actualizada después de cambios → Solucionado

**Para el viernes, EVITA estos errores:**
- ✅ Usa `ON DELETE CASCADE` desde el inicio
- ✅ Inserta datos de prueba en el script SQL
- ✅ Verifica IDs válidos antes de hacer POST
- ✅ Recrea la BD si cambias el DbContext
- ✅ Prueba todos los endpoints antes de entregar

**¡Con esta guía y la experiencia de hoy, tu PC del viernes será mucho más fácil! 🚀**

### Orden Recomendado:

1. Base de datos + datos de prueba ✅
2. Entidades ✅
3. DbContext ✅
4. DTOs ✅
5. Repository + Service ✅
6. Controladores ✅
7. Configuración ✅
8. Postman ✅
9. Documentación ✅
10. Pruebas finales ✅

---

## 📞 RECURSOS DE REFERENCIA

### Proyectos:
- **Proyecto de Referencia:** `C:\Users\Marjory Astrid\source\repos\OficialUESAN.Ecommerce`
- **Este Proyecto:** `C:\Users\Marjory Astrid\Desktop\ProyectoReservaCanchas`

### Documentación en Este Proyecto:
- `README.md` - Documentación completa
- `EVIDENCIAS.md` - Código fuente de cada componente
- `TODO.md` - Lista de tareas completadas
- `INSTRUCCIONES_RAPIDAS.md` - Guía de ejecución rápida
- `GUIA_PARA_FUTURAS_PC.md` - Este archivo

### Archivos Clave para Revisar:
- `WebAPI/Program.cs` - Inyección de dependencias
- `WebAPI/Properties/launchSettings.json` - Configuración de puerto
- `Infrastructure/Data/ApplicationDbContext.cs` - DbContext
- `Core/Services/ReservaService.cs` - Ejemplo de Service
- `WebAPI/Controllers/ReservasController.cs` - Controlador con Repository

---

## 🎯 PARA TU PC DEL VIERNES

### Lo que necesito que me envíes:

1. **Imágenes con las instrucciones** (como las que me enviaste hoy)
2. **Ruta del proyecto de referencia** (si hay uno)
3. **Requisitos específicos** (puerto, nombre de BD, etc.)

### Lo que yo haré:

✅ Analizar requisitos de las imágenes  
✅ Revisar proyecto de referencia  
✅ Crear estructura completa del proyecto  
✅ Implementar base de datos con datos de prueba  
✅ Implementar todos los patrones (Repository, Service, DTOs)  
✅ Configurar controladores (con y sin Repository)  
✅ Crear colección de Postman  
✅ Generar documentación completa  
✅ Configurar puerto y protocolo correctos  

### Ventaja:

Como ya hicimos este proyecto juntos, ahora sé:
- Tu estructura de carpetas preferida
- El estilo del proyecto de referencia
- Los requisitos típicos de tus PCs
- La configuración específica que necesitas

**Será más rápido y eficiente el viernes. 🚀**

---

## 📝 NOTAS FINALES

- Esta guía contiene TODO lo que necesitas
- Revísala antes de tu PC del viernes
- Usa este proyecto como referencia
- No olvides los datos de prueba
- Puerto 5231 con HTTP siempre

**¡Buena suerte en tu PC! 🎓**

---

**Fecha de creación:** Diciembre 2024  
**Proyecto:** Sistema de Reservas de Canchas Deportivas  
**Curso:** Desarrollo de Aplicaciones Web - UESAN

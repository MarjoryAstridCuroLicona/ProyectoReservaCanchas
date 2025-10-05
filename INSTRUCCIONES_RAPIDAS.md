# 🚀 INSTRUCCIONES RÁPIDAS DE EJECUCIÓN

## Sistema de Reservas de Canchas Deportivas

---

## ⚡ Inicio Rápido (5 minutos)

### Paso 1: Crear la Base de Datos (2 min)

1. Abrir **SQL Server Management Studio** o **Azure Data Studio**
2. Conectarse a tu servidor local
3. Abrir el archivo: `Database/ScriptCreacion.sql`
4. Ejecutar el script completo (F5)

```sql
-- El script creará:
-- ✓ Base de datos: ReservaCanchasDB
-- ✓ Tabla: Canchas
-- ✓ Tabla: Reservas
```

### Paso 2: Configurar Connection String (1 min)

Editar `WebAPI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DevConnection": "Server=localhost;Database=ReservaCanchasDB;Integrated Security=True;TrustServerCertificate=True"
  }
}
```

**Nota:** Si tu servidor SQL tiene otro nombre, cambia `localhost` por tu servidor.

### Paso 3: Ejecutar el Proyecto (2 min)

Opción A - Visual Studio:
```
1. Abrir ProyectoReservaCanchas.sln
2. Establecer WebAPI como proyecto de inicio
3. Presionar F5 o clic en "Run"
```

Opción B - Terminal:
```bash
cd ProyectoReservaCanchas/WebAPI
dotnet restore
dotnet run
```

### Paso 4: Verificar que Funciona

La API estará disponible en:
- **HTTP:** http://localhost:5231
- **Swagger:** http://localhost:5231/swagger

---

## 🧪 Probar con Postman (5 minutos)

### Importar Colección

1. Abrir Postman
2. Clic en "Import"
3. Seleccionar: `Postman/ReservaCanchas.postman_collection.json`
4. Clic en "Import"

### Secuencia de Pruebas Recomendada

#### 1. Crear una Cancha
```
POST http://localhost:5231/api/Canchas
Body:
{
  "nombre": "Cancha de Fútbol Principal",
  "tipo": "Fútbol 11",
  "ubicacion": "Zona Norte - Campo A"
}
```

#### 2. Listar Canchas
```
GET http://localhost:5231/api/Canchas
```

#### 3. Crear una Reserva
```
POST http://localhost:5231/api/Reservas
Body:
{
  "fecha": "2024-12-20",
  "horaInicio": "10:00:00",
  "horaFin": "11:30:00",
  "clienteNombre": "Juan Pérez García",
  "canchaId": 1
}
```

#### 4. Listar Reservas
```
GET http://localhost:5231/api/Reservas
```

#### 5. Actualizar Reserva
```
PUT http://localhost:5231/api/Reservas/1
Body:
{
  "id": 1,
  "fecha": "2024-12-20",
  "horaInicio": "14:00:00",
  "horaFin": "15:30:00",
  "clienteNombre": "Juan Pérez García",
  "canchaId": 1
}
```

#### 6. Eliminar Reserva
```
DELETE http://localhost:5231/api/Reservas/1
```

---

## 🔧 Solución de Problemas Comunes

### Error: "Cannot connect to SQL Server"

**Solución:**
1. Verificar que SQL Server esté corriendo
2. Revisar el nombre del servidor en appsettings.json
3. Probar la conexión en SSMS primero

### Error: "Database does not exist"

**Solución:**
1. Ejecutar el script `Database/ScriptCreacion.sql`
2. Verificar que la base de datos se creó correctamente

### Error: "Port already in use"

**Solución:**
1. Cambiar el puerto en `WebAPI/Properties/launchSettings.json`
2. O detener la aplicación que está usando el puerto

### Error: "Swagger not found"

**Solución:**
1. Verificar que estás en modo Development
2. Navegar a: http://localhost:5231/swagger

---

## 📝 Comandos Útiles

### Compilar el proyecto
```bash
dotnet build
```

### Limpiar compilación
```bash
dotnet clean
```

### Restaurar paquetes
```bash
dotnet restore
```

### Ver información del proyecto
```bash
dotnet --info
```

### Ejecutar en modo watch (auto-reload)
```bash
dotnet watch run
```

---

## 📊 Endpoints Disponibles

### Canchas (Sin Repository)
| Método | URL | Descripción |
|--------|-----|-------------|
| GET | /api/Canchas | Listar todas |
| GET | /api/Canchas/{id} | Obtener por ID |
| POST | /api/Canchas | Crear nueva |
| PUT | /api/Canchas/{id} | Actualizar |
| DELETE | /api/Canchas/{id} | Eliminar |

### Reservas (Con Repository Pattern)
| Método | URL | Descripción |
|--------|-----|-------------|
| GET | /api/Reservas | Listar todas |
| GET | /api/Reservas/{id} | Obtener por ID |
| POST | /api/Reservas | Crear nueva |
| PUT | /api/Reservas/{id} | Actualizar |
| DELETE | /api/Reservas/{id} | Eliminar |

---

## 🎯 Verificación Rápida

### ✅ Checklist de Funcionamiento

- [ ] Base de datos creada
- [ ] Connection string configurado
- [ ] Proyecto compila sin errores
- [ ] API ejecutándose
- [ ] Swagger accesible
- [ ] POST Cancha funciona
- [ ] GET Canchas retorna datos
- [ ] POST Reserva funciona
- [ ] GET Reservas retorna datos con información de Cancha

---

## 📚 Documentación Completa

Para más detalles, consultar:
- **README.md** - Documentación completa del proyecto
- **EVIDENCIAS.md** - Evidencias de la práctica calificada
- **TODO.md** - Lista de tareas completadas

---

## 🆘 Ayuda Adicional

Si tienes problemas:
1. Revisar los logs en la consola
2. Verificar que todos los paquetes NuGet están instalados
3. Asegurarse de tener .NET 9 SDK instalado
4. Consultar la documentación completa en README.md

---

## ⏱️ Tiempo Estimado Total

- Configuración inicial: **5 minutos**
- Pruebas con Postman: **5 minutos**
- **Total: 10 minutos** para tener el proyecto funcionando

---

**¡Listo para usar!** 🎉

El proyecto está completamente funcional y cumple con todos los requisitos de la práctica calificada.

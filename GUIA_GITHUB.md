# 📘 GUÍA COMPLETA: CÓMO SUBIR TU PROYECTO A GITHUB

## 🎯 Objetivo
Subir el proyecto "ProyectoReservaCanchas" a GitHub para tener un respaldo en la nube y poder compartirlo.

---

## 📋 REQUISITOS PREVIOS

### 1. Tener Git Instalado
Verifica si tienes Git instalado:
```bash
git --version
```

Si no está instalado, descárgalo de: https://git-scm.com/download/win

### 2. Tener una Cuenta de GitHub
- Si no tienes cuenta, créala en: https://github.com/signup
- Es gratis y solo necesitas un email

---

## 🚀 PASOS PARA SUBIR EL PROYECTO

### PASO 1: Configurar Git (Solo la Primera Vez)

Abre una terminal (CMD o PowerShell) y configura tu nombre y email:

```bash
git config --global user.name "Tu Nombre"
git config --global user.email "tu-email@ejemplo.com"
```

**Ejemplo:**
```bash
git config --global user.name "Marjory Astrid"
git config --global user.email "marjory@ejemplo.com"
```

---

### PASO 2: Crear un Repositorio en GitHub

1. Ve a https://github.com
2. Haz clic en el botón **"+"** (arriba a la derecha)
3. Selecciona **"New repository"**
4. Completa los datos:
   - **Repository name:** `ProyectoReservaCanchas`
   - **Description:** `Sistema de Reservas de Canchas Deportivas - UESAN`
   - **Visibility:** 
     - ✅ **Public** (si quieres que sea visible para todos)
     - ✅ **Private** (si solo tú puedes verlo)
   - ❌ **NO** marques "Add a README file"
   - ❌ **NO** marques "Add .gitignore"
   - ❌ **NO** marques "Choose a license"
5. Haz clic en **"Create repository"**

---

### PASO 3: Inicializar Git en tu Proyecto

Abre una terminal en la carpeta del proyecto:

```bash
cd C:\Users\Marjory Astrid\Desktop\ProyectoReservaCanchas
```

Inicializa Git:
```bash
git init
```

Deberías ver: `Initialized empty Git repository in...`

---

### PASO 4: Agregar Archivos al Repositorio

Agrega todos los archivos:
```bash
git add .
```

El punto (`.`) significa "todos los archivos". El `.gitignore` ya está configurado para ignorar archivos innecesarios.

---

### PASO 5: Hacer el Primer Commit

Un commit es como una "foto" de tu proyecto en este momento:

```bash
git commit -m "Initial commit: Sistema de Reservas de Canchas Deportivas"
```

---

### PASO 6: Conectar con GitHub

Copia la URL de tu repositorio de GitHub. Se verá algo así:
```
https://github.com/TuUsuario/ProyectoReservaCanchas.git
```

Conecta tu proyecto local con GitHub:
```bash
git remote add origin https://github.com/TuUsuario/ProyectoReservaCanchas.git
```

**Reemplaza `TuUsuario` con tu nombre de usuario de GitHub**

---

### PASO 7: Subir el Proyecto a GitHub

Sube tu proyecto:
```bash
git branch -M main
git push -u origin main
```

**Nota:** Te pedirá autenticación. Usa tu usuario y contraseña de GitHub (o token de acceso personal).

---

## ✅ VERIFICACIÓN

1. Ve a tu repositorio en GitHub: `https://github.com/TuUsuario/ProyectoReservaCanchas`
2. Deberías ver todos tus archivos
3. El README.md se mostrará automáticamente en la página principal

---

## 🔄 COMANDOS PARA FUTURAS ACTUALIZACIONES

Cuando hagas cambios en tu proyecto y quieras subirlos a GitHub:

### 1. Ver qué archivos cambiaron:
```bash
git status
```

### 2. Agregar los cambios:
```bash
git add .
```

### 3. Hacer commit con un mensaje descriptivo:
```bash
git commit -m "Descripción de los cambios"
```

**Ejemplos de mensajes:**
- `"Fix: Corregido error de clave foránea"`
- `"Add: Agregados datos de prueba"`
- `"Update: Actualizada documentación"`

### 4. Subir los cambios:
```bash
git push
```

---

## 📝 COMANDOS ÚTILES DE GIT

### Ver el historial de commits:
```bash
git log
```

### Ver el estado actual:
```bash
git status
```

### Ver las diferencias:
```bash
git diff
```

### Descargar cambios de GitHub:
```bash
git pull
```

### Ver repositorios remotos:
```bash
git remote -v
```

---

## 🔐 AUTENTICACIÓN EN GITHUB

### Opción 1: HTTPS con Token (Recomendado)

GitHub ya no acepta contraseñas. Necesitas un **Personal Access Token**:

1. Ve a GitHub → Settings → Developer settings → Personal access tokens → Tokens (classic)
2. Clic en "Generate new token" → "Generate new token (classic)"
3. Dale un nombre: "ProyectoReservaCanchas"
4. Selecciona permisos: ✅ **repo** (todos los sub-permisos)
5. Clic en "Generate token"
6. **COPIA EL TOKEN** (solo se muestra una vez)
7. Usa este token como contraseña cuando Git te lo pida

### Opción 2: SSH (Avanzado)

Si prefieres SSH, sigue esta guía: https://docs.github.com/es/authentication/connecting-to-github-with-ssh

---

## 📂 ESTRUCTURA QUE SE SUBIRÁ

```
ProyectoReservaCanchas/
├── .gitignore                    ← Ignora archivos innecesarios
├── README.md                     ← Documentación principal
├── EVIDENCIAS.md                 ← Código fuente
├── TODO.md                       ← Tareas completadas
├── INSTRUCCIONES_RAPIDAS.md      ← Guía rápida
├── GUIA_PARA_FUTURAS_PC.md       ← Guía para el viernes
├── GUIA_GITHUB.md                ← Esta guía
├── Core/                         ← Código fuente
├── Infrastructure/               ← Código fuente
├── WebAPI/                       ← Código fuente
├── Database/                     ← Scripts SQL
└── Postman/                      ← Colección de Postman
```

**NO se subirán:**
- Carpetas `bin/` y `obj/` (archivos compilados)
- Carpeta `.vs/` (configuración de Visual Studio)
- Archivos temporales
- Archivos de caché

---

## ⚠️ ERRORES COMUNES Y SOLUCIONES

### Error: "fatal: not a git repository"
**Solución:** Asegúrate de estar en la carpeta correcta y ejecuta `git init`

### Error: "remote origin already exists"
**Solución:** 
```bash
git remote remove origin
git remote add origin https://github.com/TuUsuario/ProyectoReservaCanchas.git
```

### Error: "failed to push some refs"
**Solución:**
```bash
git pull origin main --rebase
git push origin main
```

### Error: "Authentication failed"
**Solución:** Usa un Personal Access Token en lugar de tu contraseña

---

## 🎯 PARA TU PC DEL VIERNES

### Antes del Examen:
1. Crea el repositorio en GitHub
2. Sube el proyecto completo
3. Verifica que todo esté en GitHub

### Durante el Examen:
1. Trabaja normalmente en tu proyecto
2. Haz commits frecuentes:
   ```bash
   git add .
   git commit -m "Descripción del cambio"
   ```
3. Sube cambios periódicamente:
   ```bash
   git push
   ```

### Al Terminar:
1. Haz el commit final:
   ```bash
   git add .
   git commit -m "Proyecto completo - Práctica Calificada"
   git push
   ```
2. Copia la URL de tu repositorio
3. Compártela con tu profesor

---

## 📋 CHECKLIST PARA SUBIR A GITHUB

- [ ] Git instalado y configurado
- [ ] Cuenta de GitHub creada
- [ ] Repositorio creado en GitHub
- [ ] `.gitignore` en la carpeta del proyecto
- [ ] `git init` ejecutado
- [ ] `git add .` ejecutado
- [ ] `git commit -m "mensaje"` ejecutado
- [ ] `git remote add origin URL` ejecutado
- [ ] `git push -u origin main` ejecutado
- [ ] Verificado en GitHub que todo está subido

---

## 💡 TIPS IMPORTANTES

1. **Commits frecuentes:** Haz commits cada vez que completes una funcionalidad
2. **Mensajes claros:** Usa mensajes descriptivos en los commits
3. **Push regular:** Sube cambios a GitHub frecuentemente
4. **Verifica en GitHub:** Siempre verifica que los cambios se subieron correctamente
5. **Backup:** GitHub es tu respaldo, úsalo como tal

---

## 🔗 RECURSOS ÚTILES

- **Documentación de Git:** https://git-scm.com/doc
- **Guía de GitHub:** https://docs.github.com/es
- **Cheat Sheet de Git:** https://education.github.com/git-cheat-sheet-education.pdf
- **Tutorial interactivo:** https://learngitbranching.js.org/?locale=es_ES

---

## 📞 COMANDOS RÁPIDOS DE REFERENCIA

```bash
# Configuración inicial (una sola vez)
git config --global user.name "Tu Nombre"
git config --global user.email "tu-email@ejemplo.com"

# Iniciar repositorio
git init

# Agregar archivos
git add .

# Hacer commit
git commit -m "Mensaje descriptivo"

# Conectar con GitHub
git remote add origin https://github.com/TuUsuario/Repositorio.git

# Subir a GitHub
git branch -M main
git push -u origin main

# Actualizaciones futuras
git add .
git commit -m "Descripción de cambios"
git push
```

---

## ✅ RESUMEN EJECUTIVO

**Para subir tu proyecto a GitHub:**

1. Instala Git
2. Crea repositorio en GitHub
3. Abre terminal en tu proyecto
4. Ejecuta:
   ```bash
   git init
   git add .
   git commit -m "Initial commit"
   git remote add origin https://github.com/TuUsuario/ProyectoReservaCanchas.git
   git branch -M main
   git push -u origin main
   ```
5. ¡Listo! Tu proyecto está en GitHub

**Para actualizaciones:**
```bash
git add .
git commit -m "Descripción"
git push
```

---

**¡Tu proyecto ahora está respaldado en la nube y listo para compartir! 🚀**

---

**Fecha de creación:** Diciembre 2024  
**Proyecto:** Sistema de Reservas de Canchas Deportivas  
**Curso:** Desarrollo de Aplicaciones Web - UESAN

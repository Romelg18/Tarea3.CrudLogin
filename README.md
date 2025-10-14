# Tarea 3 – CRUD + Login 

**Autor:** Romel Gualoto  
**Materia:** Ingeniería Web  
**Proyecto:** Aplicación MVC con autenticación  y CRUD de Mascotas 

---

## Descripción

Esta aplicación implementa un sistema **CRUD (Create, Read, Update, Delete)** para gestionar mascotas, utilizando el patrón **Modelo-Vista-Controlador (MVC)** en ASP.NET Core.

Incluye un sistema de **autenticación con Identity**, que garantiza que las **rutas del CRUD estén protegidas** mediante el atributo `[Authorize]`.  
De esta forma, ningún usuario no autenticado puede acceder a las páginas del CRUD.
---

## Tecnologías Utilizadas

- **ASP.NET Core 8 (MVC)**
- **Entity Framework Core** (ORM)
- **Identity** (autenticación y registro de usuarios)
- **SQLite** (base de datos local)
- **Bootstrap 5 + Bootstrap Icons** (interfaz y diseño responsive)
---

## Requisitos Previos

- Tener instalado el **.NET 8 SDK**
- Visual Studio 2022 o Visual Studio Code
- Git

---

## Instrucciones de Ejecución

**Clonar el repositorio y restaurar dependencias:**
bash
dotnet restore 

**Ejecutar migraciones para crear la base:** 
dotnet ef database update

**Correr la aplicacion :** 
dotnet run

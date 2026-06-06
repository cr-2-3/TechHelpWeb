# TechHelpWeb — Sistema de Soporte Técnico

Sistema web desarrollado en ASP.NET Core MVC para gestionar solicitudes de soporte técnico institucional.

## Tecnologías
- ASP.NET Core MVC .NET 10
- Entity Framework Core + SQLite
- API RESTful
- Bootstrap 5
- BCrypt para contraseñas

## Funcionalidades
- Login y gestión de sesiones
- Roles: Administrador, Soporte, Usuario
- Perfil de usuario editable
- Registro y seguimiento de tickets de soporte
- API REST: GET, POST, PUT, DELETE

## Usuarios de prueba
| Correo | Contraseña | Rol |
|---|---|---|
| admin@techhelp.cl | Admin123* | Administrador |
| soporte@techhelp.cl | Soporte123* | Soporte |
| usuario@techhelp.cl | Usuario123* | Usuario |

## Cómo ejecutar
```bash
mkdir Data
dotnet run
```
Abrir http://localhost:5000

## Autor
Claudio Reyes — Programación .NET — Evaluación Final Unidad II
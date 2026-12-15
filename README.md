# TecnoMarket - EcommerceApi

## Actividad 7 - API RESTful

Universidad Privada Domingo Savio  
Asignatura: Programación Web I  
Estudiante: Sergio Mendoza

## Descripción

API RESTful para un sistema de comercio electrónico de productos tecnológicos, desarrollada con ASP.NET Core Web API, PostgreSQL y Entity Framework Core.

## Tecnologías

- C# y .NET 8.
- PostgreSQL.
- Entity Framework Core.
- Swagger.
- LINQ.
- Patrón Repository.
- Inyección de dependencias.
- DTOs y clases POCO.

## Servicios web

- GET /api/productos/buscar: catálogo con filtros dinámicos.
- POST /api/pedidos: procesamiento transaccional de compras.
- GET /api/pedidos/{id}: consulta de pedidos.
- GET /api/reportes/resumen-ecommerce: analítica de ventas e inventario crítico.

## Instalación y ejecución

1. Clonar el repositorio.
2. Crear una base de datos PostgreSQL llamada ecommerce_db.
3. Ejecutar dotnet restore.
4. Configurar la cadena de conexión mediante dotnet user-secrets.
5. Instalar dotnet-ef versión 8.0.11 si no está disponible.
6. Ejecutar dotnet ef database update.
7. Ejecutar dotnet run --launch-profile http.
8. Abrir /swagger en la dirección indicada por la terminal.

## Arquitectura

El proyecto aplica separación de responsabilidades mediante las capas Models, DTOs, Interfaces, Repositories, Services, Data y Controllers/Api.

## Objetivos de Desarrollo Sostenible

ODS 8: Trabajo decente y crecimiento económico.

ODS 9: Industria, innovación e infraestructura.

El sistema contribuye a la digitalización comercial mediante la automatización de pedidos, inventarios y análisis de ventas.

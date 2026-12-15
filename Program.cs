
using Microsoft.EntityFrameworkCore;
using EcommerceApi.Data;
using EcommerceApi.Interfaces;
using EcommerceApi.Repositories;
using EcommerceApi.Services;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Leer directamente appsettings.json
var configuracion = new ConfigurationBuilder()
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

// Obtener la cadena de conexion
var cadenaConexion = configuracion
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(cadenaConexion))
{
    throw new Exception(
        "No se encontro la cadena de conexion.");
}

// Verificar configuracion sin mostrar la contraseña
var datosConexion =
    new NpgsqlConnectionStringBuilder(cadenaConexion);

Console.WriteLine("================================");
Console.WriteLine("CONEXION POSTGRESQL");
Console.WriteLine($"Servidor: {datosConexion.Host}");
Console.WriteLine($"Puerto: {datosConexion.Port}");
Console.WriteLine($"Base de datos: {datosConexion.Database}");
Console.WriteLine($"Usuario: {datosConexion.Username}");
Console.WriteLine(
    $"Contraseña configurada: {!string.IsNullOrEmpty(datosConexion.Password)}");
Console.WriteLine("================================");

// Configurar PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(cadenaConexion));

// Controladores API
builder.Services.AddControllers();

// Inyeccion de dependencias
builder.Services.AddScoped<
    IProductoRepository, ProductoRepository>();

builder.Services.AddScoped<
    IPedidoRepository, PedidoRepository>();

builder.Services.AddScoped<
    IPedidoService, PedidoService>();

// Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Habilitar Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Verificar conexion e inicializar base de datos
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    try
    {
        await context.Database.OpenConnectionAsync();

        Console.WriteLine(
            "CONEXION EXITOSA CON POSTGRESQL");

        await context.Database.CloseConnectionAsync();

        // Aplicar migraciones pendientes
        await context.Database.MigrateAsync();

        // Insertar datos iniciales
        await DbSeeder.InicializarAsync(context);

        Console.WriteLine(
            "BASE DE DATOS INICIALIZADA CORRECTAMENTE");
    }
    catch (Exception ex)
    {
        Console.WriteLine("ERROR DE BASE DE DATOS");
        Console.WriteLine(ex.Message);
        throw;
    }
}

app.Run();

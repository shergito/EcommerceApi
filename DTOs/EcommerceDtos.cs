using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTOs;

// Servicio 1: Catálogo
public record ProductoCatalogoDto(
    int Id,
    string Nombre,
    decimal Precio,
    int Stock,
    string Categoria
);

// Servicio 2: Entrada de productos
public record ItemPedidoRequestDto(
    [Range(1, int.MaxValue)] int ProductoId,
    [Range(1, 1000)] int Cantidad
);

// Servicio 2: Entrada del pedido
public record CrearPedidoDto(
    [Required, StringLength(100)] string ClienteNombre,
    [Required, EmailAddress] string ClienteEmail,
    [Required, MinLength(1)] List<ItemPedidoRequestDto> Items
);

// Servicio 2: Respuesta del pedido
public record PedidoConfirmadoDto(
    int PedidoId,
    DateTime Fecha,
    string Cliente,
    decimal Total,
    int TotalArticulos
);

// Servicio 3: Productos más vendidos
public record TopProductoDto(
    int ProductoId,
    string Nombre,
    int CantidadVendida,
    decimal IngresoGenerado
);

// Servicio 3: Stock crítico
public record StockCriticoDto(
    int ProductoId,
    string Nombre,
    int StockActual
);

// Servicio 3: Resumen general
public record ResumenEcommerceDto(
    decimal IngresosTotales,
    int TotalPedidos,
    List<TopProductoDto> TopProductos,
    List<StockCriticoDto> AlertasStock
);
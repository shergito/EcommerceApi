using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Producto> Productos { get; set; }
        = new List<Producto>();
}

public class Producto
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; } = null!;
}

public class Pedido
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [Required, StringLength(100)]
    public string ClienteNombre { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string ClienteEmail { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Total { get; set; }

    public ICollection<DetallePedido> Detalles { get; set; }
        = new List<DetallePedido>();
}

public class DetallePedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public Pedido Pedido { get; set; } = null!;

    public int ProductoId { get; set; }

    public Producto Producto { get; set; } = null!;

    public int Cantidad { get; set; }

    [Precision(18, 2)]
    public decimal PrecioUnitario { get; set; }

    [Precision(18, 2)]
    public decimal Subtotal { get; set; }
}
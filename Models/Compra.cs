using System;
using System.Collections.Generic;

namespace expoArt_Api.Models;

public partial class Compra
{
    public int CompraId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime? FechaCompra { get; set; }

    public decimal Total { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<CompraDetalle> CompraDetalles { get; set; } = new List<CompraDetalle>();

    public virtual Usuario Usuario { get; set; } = null!;
}

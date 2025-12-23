using System;
using System.Collections.Generic;

namespace expoArt_Api.Models;

public partial class CompraDetalle
{
    public int DetalleId { get; set; }

    public int CompraId { get; set; }

    public int ObraId { get; set; }

    public decimal PrecioUnitario { get; set; }

    public int Cantidad { get; set; }

    public decimal? Subtotal { get; set; }

    public virtual Compra Compra { get; set; } = null!;

    public virtual Obra Obra { get; set; } = null!;
}

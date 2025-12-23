using System;
using System.Collections.Generic;

namespace expoArt_Api.Models;

public partial class CarritoDetalle
{
    public int DetalleId { get; set; }

    public int CarritoId { get; set; }

    public int ObraId { get; set; }

    public int? Cantidad { get; set; }

    public virtual Carrito Carrito { get; set; } = null!;

    public virtual Obra Obra { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace expoArt_Api.Models;

public partial class Carrito
{
    public int CarritoId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<CarritoDetalle> CarritoDetalles { get; set; } = new List<CarritoDetalle>();

    public virtual Usuario Usuario { get; set; } = null!;
}

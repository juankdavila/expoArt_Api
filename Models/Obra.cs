using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace expoArt_Api.Models;

public partial class Obra
{
    public int ObraId { get; set; }

    public int UsuarioId { get; set; }

    public int CategoriaId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Imagen { get; set; } = null!;

    public DateTime? FechaPublicacion { get; set; }

    public decimal Precio { get; set; }

    public bool? Disponible { get; set; }

    [Column("estado_obra")]
    public byte Estado_Obra { get; set; }
    public bool Destacada { get; set; }
    
    public virtual ICollection<CarritoDetalle> CarritoDetalles { get; set; } = new List<CarritoDetalle>();

    public virtual Categoria? Categoria { get; set; }

    public virtual ICollection<CompraDetalle> CompraDetalles { get; set; } = new List<CompraDetalle>();

    public virtual Usuario? Usuario { get; set; }
}

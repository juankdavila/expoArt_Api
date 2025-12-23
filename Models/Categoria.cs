using System;
using System.Collections.Generic;

namespace expoArt_Api.Models;

public partial class Categoria
{
    public int CategoriaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Slug { get; set; } = null!; // 👈 IMPORTANTE
    public virtual ICollection<Obra> Obras { get; set; } = new List<Obra>();
}

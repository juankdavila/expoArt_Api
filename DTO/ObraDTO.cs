namespace expoArt_Api.DTO
{
    public class ObraDTO
    {
        public int ObraId { get; set; }
        public string Titulo { get; set; } = null!;
        public string Imagen { get; set; } = null!;
        public byte Estado_Obra { get; set; }
        public bool Destacada { get; set; }
        public DateTime? FechaPublicacion { get; set; }
        public string NombreUsuario { get; set; } = null!;
        public string NombreCategoria { get; set; } = null!;
    }
}

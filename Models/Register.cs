using System.ComponentModel.DataAnnotations;

namespace expoArt_Api.Models
{
    public class Register
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Contrasena { get; set; } = string.Empty;

        public string? ClaveAdmin { get; set; }
    }
}

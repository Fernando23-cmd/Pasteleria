using System.ComponentModel.DataAnnotations;

namespace Pasteleria.Tienda.PL.GUI.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
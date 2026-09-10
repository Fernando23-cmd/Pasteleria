using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteleria.Tienda.Domain.BL.BE.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string Rol { get; set; } = "Cliente";
        public bool Estado { get; set; } = true;

        public string? FotoUrl { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;


    }
}

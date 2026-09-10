using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteleria.Tienda.Domain.BL.BE.Entities
{
    public class ProductoVariante
    {
        public int IdVariante { get; set; }
        public int IdProducto { get; set; }
        public string NombrePresentacion { get; set; } = string.Empty; 
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? ImagenUrl { get; set; }
        public bool EsPredeterminada { get; set; }
        public bool Estado { get; set; } = true;
    }
}

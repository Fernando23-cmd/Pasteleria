using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteleria.Tienda.Domain.BL.BE.Entities
{
    public class CarritoItem
    {
        public int IdProducto { get; set; }
        public int? IdVariante { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string? NombrePresentacion { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public int StockDisponible { get; set; }

        public decimal Subtotal => PrecioUnitario * Cantidad;

        public string Clave => $"{IdProducto}-{IdVariante}";
    }
}
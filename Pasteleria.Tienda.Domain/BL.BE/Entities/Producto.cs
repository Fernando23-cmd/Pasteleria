using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteleria.Tienda.Domain.BL.BE.Entities
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string? Tamano { get; set; }
        public string? Sabores { get; set; }
        public decimal Precio { get; set; }
        public decimal? PrecioOferta { get; set; }
        public int Stock { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public string? ImagenUrl2 { get; set; }
        public string? ImagenUrl3 { get; set; }
        public decimal Rating { get; set; } = 4.5m;
        public bool Destacado { get; set; }
        public bool Estado { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool TieneOferta => PrecioOferta.HasValue && PrecioOferta.Value > 0 && PrecioOferta.Value < Precio;

        public decimal PrecioFinal => TieneOferta ? PrecioOferta!.Value : Precio;

        public int PorcentajeDescuento => TieneOferta && Precio > 0
            ? (int)Math.Round((1 - (PrecioOferta!.Value / Precio)) * 100)
            : 0;

        public string[] ListaTamanos => string.IsNullOrWhiteSpace(Tamano)
            ? Array.Empty<string>()
            : Tamano.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        public (string Nombre, string Hex)[] ListaSabores
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Sabores)) return Array.Empty<(string, string)>();

                var partes = Sabores.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var lista = new (string, string)[partes.Length];

                for (int i = 0; i < partes.Length; i++)
                {
                    var sub = partes[i].Split(':', StringSplitOptions.TrimEntries);
                    lista[i] = sub.Length == 2 ? (sub[0], sub[1]) : (sub[0], "#5C3A21");
                }

                return lista;
            }
        }
    }
}

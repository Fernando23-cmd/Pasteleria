using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteleria.Tienda.Domain.BL.BE.Entities
{
    public class Direccion
    {
        public int IdDireccion { get; set; }
        public int IdUsuario { get; set; }
        public string Calle { get; set; } = string.Empty;
        public string Distrito { get; set; } = string.Empty;
        public string? Referencia { get; set; }
        public bool Predeterminada { get; set; }

        public string? Departamento { get; set; }
        public string? Provincia { get; set; }
        public string Etiqueta { get; set; } = "Casa";
        public string? NombreContacto { get; set; }
        public string? Telefono { get; set; }
        public decimal? Latitud { get; set; }
        public decimal? Longitud { get; set; }

        public string DireccionCompleta =>
            string.Join(", ", new[] { Calle, Distrito, Provincia, Departamento }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
    }
}

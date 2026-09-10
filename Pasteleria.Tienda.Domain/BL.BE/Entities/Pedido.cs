using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pasteleria.Tienda.Domain.BL.BE.Entities
{
    public class Pedido
    {
        public int IdPedido { get; set; }
        public int IdUsuario { get; set; }
        public int? IdDireccion { get; set; }
        public DateTime FechaPedido { get; set; } = DateTime.Now;
        public DateTime? FechaEntrega { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string? MetodoPago { get; set; }
        public decimal Total { get; set; }
        public string? MotivoCancelacion { get; set; }
        public List<PedidoDetalle> Detalles { get; set; } = new();
    }
}

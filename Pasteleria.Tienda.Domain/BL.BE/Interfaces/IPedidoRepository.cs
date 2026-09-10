using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IPedidoRepository
    {
        int Crear(Pedido pedido);
        List<Pedido> ListarTodos();
        List<Pedido> ListarPorUsuario(int idUsuario);
        Pedido? ObtenerPorId(int idPedido);
        void ActualizarEstado(int idPedido, string estado, string? motivoCancelacion = null);
        List<(string NombreProducto, int CantidadVendida, decimal TotalVendido)> TopProductos(int cantidad);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;

namespace Pasteleria.Tienda.Application.BL.BC.Service
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repository;

        public PedidoService(IPedidoRepository repository)
        {
            _repository = repository;
        }

        public int Crear(Pedido pedido) => _repository.Crear(pedido);

        public List<Pedido> ListarTodos() => _repository.ListarTodos();

        public List<Pedido> ListarPorUsuario(int idUsuario) => _repository.ListarPorUsuario(idUsuario);

        public Pedido? ObtenerPorId(int idPedido) => _repository.ObtenerPorId(idPedido);

        public void ActualizarEstado(int idPedido, string estado, string? motivoCancelacion = null)
         => _repository.ActualizarEstado(idPedido, estado, motivoCancelacion);

        public List<(string NombreProducto, int CantidadVendida, decimal TotalVendido)> TopProductos(int cantidad)
            => _repository.TopProductos(cantidad);
    }
}

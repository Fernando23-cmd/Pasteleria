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
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;

        public ProductoService(IProductoRepository repository)
        {
            _repository = repository;
        }

        public List<Producto> Listar(string? categoria = null, bool? soloOfertas = null, string? busqueda = null, bool soloActivos = true)
            => _repository.Listar(categoria, soloOfertas, busqueda, soloActivos);

        public List<Producto> ListarDestacados(int cantidad = 6)
            => _repository.ListarDestacados(cantidad);

        public Producto? ObtenerPorId(int idProducto)
            => _repository.ObtenerPorId(idProducto);

        public void Crear(Producto producto)
            => _repository.Crear(producto);

        public void Actualizar(Producto producto)
            => _repository.Actualizar(producto);

        public void CambiarEstado(int idProducto, bool estado)
            => _repository.CambiarEstado(idProducto, estado);

        public void DescontarStock(int idProducto, int cantidad)
            => _repository.DescontarStock(idProducto, cantidad);
    }
}

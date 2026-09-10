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
    public class ProductoVarianteService : IProductoVarianteService
    {
        private readonly IProductoVarianteRepository _repository;

        public ProductoVarianteService(IProductoVarianteRepository repository)
        {
            _repository = repository;
        }

        public List<ProductoVariante> ListarPorProducto(int idProducto) => _repository.ListarPorProducto(idProducto);

        public ProductoVariante? ObtenerPorId(int idVariante) => _repository.ObtenerPorId(idVariante);

        public void Crear(ProductoVariante variante) => _repository.Crear(variante);

        public void Actualizar(ProductoVariante variante) => _repository.Actualizar(variante);
    }
}

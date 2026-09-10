using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IProductoVarianteService
    {
        List<ProductoVariante> ListarPorProducto(int idProducto);
        ProductoVariante? ObtenerPorId(int idVariante);
        void Crear(ProductoVariante variante);
        void Actualizar(ProductoVariante variante);
    }
}

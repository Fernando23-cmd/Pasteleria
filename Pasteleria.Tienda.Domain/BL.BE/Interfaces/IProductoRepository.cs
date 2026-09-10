using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IProductoRepository
    {
        List<Producto> Listar(string? categoria, bool? soloOfertas, string? busqueda, bool soloActivos);
        List<Producto> ListarDestacados(int cantidad);
        Producto? ObtenerPorId(int idProducto);
        void Crear(Producto producto);
        void Actualizar(Producto producto);
        void CambiarEstado(int idProducto, bool Estado);
        void DescontarStock(int idProducto, int cantidad);
    }
}

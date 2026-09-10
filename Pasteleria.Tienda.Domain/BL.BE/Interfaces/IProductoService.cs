using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IProductoService
    {
        List<Producto> Listar(string? categoria = null, bool? soloOfertas = null, string? busqueda = null, bool soloActivos = true );
        List<Producto> ListarDestacados(int cantidad = 6);
        Producto? ObtenerPorId(int idProducto);
        void Crear(Producto producto);
        void Actualizar(Producto producto);
        void CambiarEstado(int idProducto, bool estado);
        void DescontarStock(int idProducto, int cantidad);

    }
}

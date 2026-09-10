using Microsoft.AspNetCore.Mvc;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.PL.GUI.Helpers;

namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class CarritoController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly IProductoVarianteService _varianteService;

        public CarritoController(IProductoService productoService, IProductoVarianteService varianteService)
        {
            _productoService = productoService;
            _varianteService = varianteService;
        }

        public IActionResult Index()
        {
            var items = CarritoSesion.Obtener(HttpContext);
            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);
            return View(items);
        }

        [HttpPost]
        public IActionResult Agregar(int idProducto, int? idVariante, int cantidad)
        {
            var producto = _productoService.ObtenerPorId(idProducto);
            if (producto == null) return NotFound();

            string nombrePresentacion = string.Empty;
            string imagenUrl = producto.ImagenUrl;
            decimal precio = producto.PrecioFinal;
            int stock = producto.Stock;

            if (idVariante.HasValue)
            {
                var variante = _varianteService.ObtenerPorId(idVariante.Value);
                if (variante != null)
                {
                    nombrePresentacion = variante.NombrePresentacion;
                    imagenUrl = variante.ImagenUrl ?? producto.ImagenUrl;
                    precio = variante.Precio;
                    stock = variante.Stock;
                }
            }

            var item = new CarritoItem
            {
                IdProducto = producto.IdProducto,
                IdVariante = idVariante,
                NombreProducto = producto.Nombre,
                NombrePresentacion = nombrePresentacion,
                ImagenUrl = imagenUrl,
                PrecioUnitario = precio,
                Cantidad = cantidad <= 0 ? 1 : cantidad,
                StockDisponible = stock
            };

            CarritoSesion.Agregar(HttpContext, item);

            return Ok(new { cantidadTotal = CarritoSesion.CantidadTotal(HttpContext) });
        }

        [HttpPost]
        public IActionResult ActualizarCantidad(string clave, int cantidad)
        {
            CarritoSesion.ActualizarCantidad(HttpContext, clave, cantidad);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(string clave)
        {
            CarritoSesion.Eliminar(HttpContext, clave);
            return RedirectToAction("Index");
        }
    }
}

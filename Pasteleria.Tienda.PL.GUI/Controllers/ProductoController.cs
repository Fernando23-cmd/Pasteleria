using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.PL.GUI.Helpers;

namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly IProductoVarianteService _varianteService;

        private static readonly string[] Categorias =
        {
            "Tortas", "Tartas y Pies", "Cupcakes", "Donas", "Galletas",
            "Panadería", "Pastelería", "Chocolatería", "Postres", "Bebidas"
        };

        public ProductoController(IProductoService productoService, IProductoVarianteService varianteService)
        {
            _productoService = productoService;
            _varianteService = varianteService;
        }

        public IActionResult Index(string? categoria, string? busqueda, decimal? precioMin, decimal? precioMax)
        {
            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);

            var todos = _productoService.Listar(soloActivos: true);
            var filtrados = _productoService.Listar(categoria: categoria, soloOfertas: null, busqueda: busqueda, soloActivos: true);

            if (precioMin.HasValue)
                filtrados = filtrados.Where(p => p.PrecioFinal >= precioMin.Value).ToList();
            if (precioMax.HasValue)
                filtrados = filtrados.Where(p => p.PrecioFinal <= precioMax.Value).ToList();

            ViewBag.Categorias = Categorias;
            ViewBag.ConteoCategorias = Categorias.ToDictionary(c => c, c => todos.Count(p => p.Categoria == c));
            ViewBag.CategoriaSeleccionada = categoria;
            ViewBag.Busqueda = busqueda;
            ViewBag.PrecioMin = precioMin;
            ViewBag.PrecioMax = precioMax;

            return View(filtrados);
        }

        public IActionResult Detalle(int id)
        {
            var producto = _productoService.ObtenerPorId(id);
            if (producto == null)
                return NotFound();

            var variantes = _varianteService.ListarPorProducto(id);
            var relacionados = _productoService.Listar(categoria: producto.Categoria, soloActivos: true)
                                                .Where(p => p.IdProducto != id)
                                                .Take(4)
                                                .ToList();

            ViewBag.Variantes = variantes;
            ViewBag.Relacionados = relacionados;
            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);

            return View(producto);
        }
    }
}
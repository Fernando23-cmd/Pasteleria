using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.PL.GUI.Helpers;

namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly IDireccionService _direccionService;
        private readonly IPedidoService _pedidoService;

        public CheckoutController(IDireccionService direccionService, IPedidoService pedidoService)
        {
            _direccionService = direccionService;
            _pedidoService = pedidoService;
        }

        public IActionResult Index()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
                return RedirectToAction("Index", "Login", new { returnUrl = "/Checkout" });

            var items = CarritoSesion.Obtener(HttpContext);
            if (!items.Any())
                return RedirectToAction("Index", "Carrito");

            ViewBag.Direcciones = _direccionService.ListarPorUsuario(idUsuario.Value);
            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);

            return View(items);
        }

        [HttpPost]
        public IActionResult Confirmar(
    int? idDireccion, string? nuevaCalle, string? nuevoDistrito, string? nuevaReferencia,
    string? nuevoDepartamento, string? nuevaProvincia, string? nuevaEtiqueta,
    string? nombreContacto, string? telefonoContacto,
    decimal? nuevaLatitud, decimal? nuevaLongitud, string metodoPago)
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
                return RedirectToAction("Index", "Login");

            var items = CarritoSesion.Obtener(HttpContext);
            if (!items.Any())
                return RedirectToAction("Index", "Carrito");

            if (idDireccion == null && !string.IsNullOrWhiteSpace(nuevaCalle))
            {
                idDireccion = _direccionService.Crear(new Direccion
                {
                    IdUsuario = idUsuario.Value,
                    Calle = nuevaCalle,
                    Distrito = nuevoDistrito ?? string.Empty,
                    Referencia = nuevaReferencia,
                    Departamento = nuevoDepartamento,
                    Provincia = nuevaProvincia,
                    Etiqueta = string.IsNullOrWhiteSpace(nuevaEtiqueta) ? "Casa" : nuevaEtiqueta,
                    NombreContacto = nombreContacto,
                    Telefono = telefonoContacto,
                    Latitud = nuevaLatitud,
                    Longitud = nuevaLongitud,
                    Predeterminada = false
                });
            }

            var pedido = new Pedido
            {
                IdUsuario = idUsuario.Value,
                IdDireccion = idDireccion,
                MetodoPago = metodoPago,
                Total = items.Sum(i => i.Subtotal),
                Detalles = items.Select(i => new PedidoDetalle
                {
                    IdProducto = i.IdProducto,
                    Cantidad = i.Cantidad,
                    PrecioUnitario = i.PrecioUnitario
                }).ToList()
            };

            var idPedido = _pedidoService.Crear(pedido);
            CarritoSesion.Vaciar(HttpContext);

            return RedirectToAction("Exito", new { id = idPedido });
        }

        public IActionResult Exito(int id)
        {
            var pedido = _pedidoService.ObtenerPorId(id);
            if (pedido == null) return NotFound();

            ViewBag.CarritoCantidad = 0;
            return View(pedido);
        }

        public IActionResult Comprobante(int id)
        {
            var pedido = _pedidoService.ObtenerPorId(id);
            if (pedido == null) return NotFound();

            return View(pedido);
        }

        public IActionResult MisPedidos()
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
                return RedirectToAction("Index", "Login", new { returnUrl = "/Checkout/MisPedidos" });

            var pedidos = _pedidoService.ListarPorUsuario(idUsuario.Value);
            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);

            return View(pedidos);
        }
    }
}

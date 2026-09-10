using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.PL.GUI.Helpers;
using Pasteleria.Tienda.PL.GUI.Models;

namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductoService _productoService;
        private readonly IMensajeContactoService _mensajeService;

        public HomeController(ILogger<HomeController> logger, IProductoService productoService, IMensajeContactoService mensajeService)
        {
            _logger = logger;
            _productoService = productoService;
            _mensajeService = mensajeService;
        }

        public IActionResult Index()
        {
            ViewBag.Nombre = HttpContext.Session.GetString("Nombre");
            ViewBag.Rol = HttpContext.Session.GetString("Rol");
            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);

            var destacados = _productoService.Listar(soloActivos: true);

            return View(destacados);
        }

        public IActionResult Nosotros() => View();

        public IActionResult Contacto() => View();

        [HttpPost]
        public IActionResult Contacto(string nombre, string correo, string asunto, string mensaje)
        {
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");

            _mensajeService.Crear(new Pasteleria.Tienda.Domain.BL.BE.Entities.MensajeContacto
            {
                Nombre = nombre,
                Correo = correo,
                Asunto = asunto,
                Mensaje = mensaje,
                IdUsuario = idUsuario
            });

            TempData["Mensaje"] = "¡Gracias por escribirnos! Te responderemos pronto.";
            return RedirectToAction("Contacto");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
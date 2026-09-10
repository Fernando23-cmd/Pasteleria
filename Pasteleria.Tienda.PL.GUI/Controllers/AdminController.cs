using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using System;
using System.Globalization;
using System.Linq;


namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class AdminController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IProductoService _productoService;
        private readonly IPedidoService _pedidoService;
        private readonly IWebHostEnvironment _entorno;
        private readonly IMensajeContactoService _mensajeService;

        public AdminController(IUsuarioService usuarioService, IProductoService productoService,
                                IPedidoService pedidoService, IWebHostEnvironment entorno, IMensajeContactoService mensajeService)
        {
            _usuarioService = usuarioService;
            _productoService = productoService;
            _pedidoService = pedidoService;
            _entorno = entorno;
            _mensajeService = mensajeService;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "ADMIN")  
            {
                context.Result = RedirectToAction("Index", "Login");
                return;
            }
            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";

            var usuarios = _usuarioService.ObtenerTodos();
            var productos = _productoService.Listar(soloActivos: false);
            var pedidos = _pedidoService.ListarTodos();

            ViewBag.TotalUsuarios = usuarios.Count;
            ViewBag.ProductosActivos = productos.Count(p => p.Estado);
            ViewBag.VentasTotales = pedidos.Where(p => p.Estado != "Cancelado").Sum(p => p.Total);
            ViewBag.PedidosPendientes = pedidos.Count(p => p.Estado == "Pendiente");

            var hoy = DateTime.Today;
            var dias = Enumerable.Range(0, 7).Select(i => hoy.AddDays(-6 + i)).ToList();
            var cultura = new CultureInfo("es-ES");

            ViewBag.EtiquetasDias = dias.Select(d => cultura.DateTimeFormat.GetAbbreviatedDayName(d.DayOfWeek)).ToList();
            ViewBag.ValoresDias = dias.Select(d => pedidos.Count(p => p.FechaPedido.Date == d)).ToList();

            return View();
        }

        public IActionResult Usuarios()
        {
            ViewData["Title"] = "Usuarios";
            var usuarios = _usuarioService.ObtenerTodos();
            return View(usuarios);
        }

        private static readonly string[] Categorias =
        {
        "Tortas", "Tartas y Pies", "Cupcakes", "Donas", "Galletas",
         "Panadería", "Pastelería", "Chocolatería", "Postres", "Bebidas"
        };

        public IActionResult Productos()
        {
            ViewData["Title"] = "Productos";
            var productos = _productoService.Listar(soloActivos: false);
            return View(productos);
        }

        public IActionResult CrearProducto()
        {
            ViewData["Title"] = "Nuevo Producto";
            ViewBag.Categorias = Categorias;
            return View(new Producto());
        }

        [HttpPost]
        public IActionResult CrearProducto(Producto producto, IFormFile? imagen)
        {
            if (imagen == null || imagen.Length == 0)
            {
                ModelState.AddModelError("", "Debes seleccionar una imagen para el producto.");
                ViewBag.Categorias = Categorias;
                return View(producto);
            }

            producto.ImagenUrl = GuardarImagen(imagen);
            producto.Estado = true;

            _productoService.Crear(producto);

            TempData["Mensaje"] = "Producto creado correctamente.";
            return RedirectToAction("Productos");
        }

        public IActionResult EditarProducto(int id)
        {
            var producto = _productoService.ObtenerPorId(id);
            if (producto == null) return NotFound();

            ViewData["Title"] = "Editar Producto";
            ViewBag.Categorias = Categorias;
            return View(producto);
        }

        [HttpPost]
        public IActionResult EditarProducto(Producto producto, IFormFile? imagen)
        {
            if (imagen != null && imagen.Length > 0)
            {
                producto.ImagenUrl = GuardarImagen(imagen);
            }
            else
            {
               
                var existente = _productoService.ObtenerPorId(producto.IdProducto);
                if (existente != null)
                    producto.ImagenUrl = existente.ImagenUrl;
            }

            _productoService.Actualizar(producto);

            TempData["Mensaje"] = "Producto actualizado correctamente.";
            return RedirectToAction("Productos");
        }

        [HttpPost]
        public IActionResult ActivarProducto(int id)
        {
            _productoService.CambiarEstado(id, true);
            return RedirectToAction("Productos");
        }

        [HttpPost]
        public IActionResult DesactivarProducto(int id)
        {
            _productoService.CambiarEstado(id, false);
            return RedirectToAction("Productos");
        }

        private string GuardarImagen(IFormFile imagen)
        {
            var extension = Path.GetExtension(imagen.FileName);
            var nombreArchivo = $"{Guid.NewGuid()}{extension}";
            var carpeta = Path.Combine(_entorno.WebRootPath, "images", "productos");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            var rutaFisica = Path.Combine(carpeta, nombreArchivo);

            using (var stream = new FileStream(rutaFisica, FileMode.Create))
            {
                imagen.CopyTo(stream);
            }

            return $"images/productos/{nombreArchivo}";
        }

        public IActionResult Ventas()
        {
            ViewData["Title"] = "Ventas / Pedidos";

            var pedidos = _pedidoService.ListarTodos().OrderByDescending(p => p.FechaPedido).ToList();
            var usuarios = _usuarioService.ObtenerTodos().ToDictionary(u => u.IdUsuario, u => u.Nombre);

            ViewBag.NombresClientes = usuarios;
            return View(pedidos);
        }

        public IActionResult DetallePedido(int id)
        {
            var pedido = _pedidoService.ObtenerPorId(id);
            if (pedido == null) return NotFound();

            ViewData["Title"] = $"Pedido #{pedido.IdPedido}";

            var cliente = _usuarioService.ObtenerPorId(pedido.IdUsuario);
            ViewBag.Cliente = cliente;

            return View(pedido);
        }

        [HttpPost]
        public IActionResult ActualizarEstadoPedido(int id, string estado, string? motivoCancelacion)
        {
            _pedidoService.ActualizarEstado(id, estado, motivoCancelacion);
            TempData["Mensaje"] = "Estado del pedido actualizado.";
            return RedirectToAction("DetallePedido", new { id });
        }

        public IActionResult Facturacion()
        {
            ViewData["Title"] = "Facturación";

            var pedidos = _pedidoService.ListarTodos()
                                         .Where(p => p.Estado != "Cancelado")
                                         .OrderByDescending(p => p.FechaPedido)
                                         .ToList();

            var usuarios = _usuarioService.ObtenerTodos().ToDictionary(u => u.IdUsuario, u => u.Nombre);

            ViewBag.NombresClientes = usuarios;
            ViewBag.TotalFacturado = pedidos.Sum(p => p.Total);
            ViewBag.ComprobantesEmitidos = pedidos.Count;
            ViewBag.ContraentregaPendientes = pedidos.Count(p => p.MetodoPago == "Contraentrega" && p.Estado == "Pendiente");

            return View(pedidos);
        }

        public IActionResult Reportes()
        {
            ViewData["Title"] = "Reportes";

            var pedidos = _pedidoService.ListarTodos().Where(p => p.Estado != "Cancelado").ToList();
            var productos = _productoService.Listar(soloActivos: false);

            var ventasTotales = pedidos.Sum(p => p.Total);
            var pedidosRegistrados = pedidos.Count;
            var ticketPromedio = pedidosRegistrados > 0 ? ventasTotales / pedidosRegistrados : 0;

            ViewBag.VentasTotales = ventasTotales;
            ViewBag.PedidosRegistrados = pedidosRegistrados;
            ViewBag.TicketPromedio = ticketPromedio;

            ViewBag.TopProductos = _pedidoService.TopProductos(5);

            var categorias = new[] { "Tortas", "Tartas y Pies", "Cupcakes", "Donas", "Galletas",
                              "Panadería", "Pastelería", "Chocolatería", "Postres", "Bebidas" };

            ViewBag.ProductosPorCategoria = categorias
                .Select(c => new { Categoria = c, Cantidad = productos.Count(p => p.Categoria == c) })
                .Where(x => x.Cantidad > 0)
                .OrderByDescending(x => x.Cantidad)
                .ToList();

            return View();
        }

        public IActionResult Correo()
        {
            ViewData["Title"] = "Correo";
            var mensajes = _mensajeService.ListarTodos();
            ViewBag.NoLeidos = mensajes.Count(m => !m.Leido);
            return View(mensajes);
        }

        [HttpPost]
        public IActionResult MarcarLeido(int id)
        {
            _mensajeService.MarcarLeido(id);
            return RedirectToAction("Correo");
        }

        [HttpPost]
        public IActionResult ResponderMensaje(int id, string respuesta)
        {
            _mensajeService.Responder(id, respuesta);
            TempData["Mensaje"] = "Respuesta enviada correctamente.";
            return RedirectToAction("Correo");
        }
    }
}

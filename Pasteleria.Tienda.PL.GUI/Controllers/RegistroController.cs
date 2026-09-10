using Microsoft.AspNetCore.Mvc;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;

namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class RegistroController : Controller
    {
        private readonly IUsuarioService _service;

        public RegistroController(IUsuarioService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Usuario usuario)
        {
            if (!ModelState.IsValid)
                return View(usuario);

            usuario.Rol = "Cliente";
            usuario.Estado = true;

            var error = _service.Registrar(usuario);

            if (error != null)
            {
                TempData["Error"] = error;
                return View(usuario);
            }

            TempData["Mensaje"] = "Cuenta creada correctamente. Ahora puedes iniciar sesión.";
            return RedirectToAction("Index", "Login");
        }
    }
}
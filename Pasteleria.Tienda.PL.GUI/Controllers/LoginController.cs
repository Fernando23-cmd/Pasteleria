using Microsoft.AspNetCore.Mvc;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.PL.GUI.Models;

namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUsuarioService _service;

        public LoginController(IUsuarioService service)
        {
            _service = service;
        }

        public IActionResult Index(string? returnUrl)
        {
            if (HttpContext.Session.GetString("Nombre") != null)
                return RedirigirSegunRol();

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public IActionResult Index(LoginViewModel model, string? returnUrl)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuario = _service.Login(model.Correo, model.Password);

            if (usuario == null)
            {
                ViewBag.Error = "Correo o contraseña incorrectos";
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
            HttpContext.Session.SetString("Nombre", usuario.Nombre);
            HttpContext.Session.SetString("Correo", usuario.Correo);
            HttpContext.Session.SetString("Rol", usuario.Rol);

            if (usuario.Rol == "ADMIN")
                return RedirectToAction("Index", "Admin");

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirigirSegunRol()
        {
            var rol = HttpContext.Session.GetString("Rol");
            return rol == "ADMIN"
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}
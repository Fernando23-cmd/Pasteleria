using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.PL.GUI.Helpers;

namespace Pasteleria.Tienda.PL.GUI.Controllers
{
    public class PerfilController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IWebHostEnvironment _entorno;
        private readonly IMensajeContactoService _mensajeService;

        public PerfilController(IUsuarioService usuarioService, IWebHostEnvironment entorno, IMensajeContactoService mensajeService)
        {
            _usuarioService = usuarioService;
            _entorno = entorno;
            _mensajeService = mensajeService;
        }

        private int? IdUsuarioActual => HttpContext.Session.GetInt32("IdUsuario");

        public IActionResult Index()
        {
            if (IdUsuarioActual == null)
                return RedirectToAction("Index", "Login", new { returnUrl = "/Perfil" });

            var usuario = _usuarioService.ObtenerPorId(IdUsuarioActual.Value);
            if (usuario == null) return NotFound();

            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);
            return View(usuario);
        }

        [HttpPost]
        public IActionResult GuardarDatos(string nombre, string correo)
        {
            if (IdUsuarioActual == null) return RedirectToAction("Index", "Login");

            var error = _usuarioService.ActualizarDatos(IdUsuarioActual.Value, nombre, correo, null);

            if (error == null)
            {
                HttpContext.Session.SetString("Nombre", nombre);
                HttpContext.Session.SetString("Correo", correo);
                TempData["Mensaje"] = "Tus datos se actualizaron correctamente.";
            }
            else
            {
                TempData["Error"] = error;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CambiarPassword(string claveActual, string claveNueva, string confirmarClave)
        {
            if (IdUsuarioActual == null) return RedirectToAction("Index", "Login");

            if (claveNueva != confirmarClave)
            {
                TempData["ErrorPassword"] = "Las contraseñas nuevas no coinciden.";
                return RedirectToAction("Index");
            }

            var error = _usuarioService.CambiarPassword(IdUsuarioActual.Value, claveActual, claveNueva);

            TempData[error == null ? "MensajePassword" : "ErrorPassword"] =
                error ?? "Tu contraseña se actualizó correctamente.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SubirFoto(IFormFile foto)
        {
            if (IdUsuarioActual == null) return RedirectToAction("Index", "Login");

            if (foto == null || foto.Length == 0)
            {
                TempData["ErrorFoto"] = "Selecciona una imagen válida.";
                return RedirectToAction("Index");
            }

            var extension = Path.GetExtension(foto.FileName);
            var nombreArchivo = $"usuario_{IdUsuarioActual.Value}{extension}";
            var carpeta = Path.Combine(_entorno.WebRootPath, "images", "perfiles");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            var rutaFisica = Path.Combine(carpeta, nombreArchivo);

            using (var stream = new FileStream(rutaFisica, FileMode.Create))
            {
                foto.CopyTo(stream);
            }

            var rutaRelativa = $"images/perfiles/{nombreArchivo}";
            _usuarioService.ActualizarFoto(IdUsuarioActual.Value, rutaRelativa);

            TempData["Mensaje"] = "Foto de perfil actualizada.";
            return RedirectToAction("Index");
        }

        public IActionResult MisMensajes()
        {
            if (IdUsuarioActual == null)
                return RedirectToAction("Index", "Login", new { returnUrl = "/Perfil/MisMensajes" });

            var mensajes = _mensajeService.ListarPorUsuario(IdUsuarioActual.Value);
            ViewBag.CarritoCantidad = CarritoSesion.CantidadTotal(HttpContext);
            return View(mensajes);
        }
    }
}

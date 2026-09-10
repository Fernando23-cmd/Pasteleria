using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;

namespace Pasteleria.Tienda.Application.BL.BC.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public Usuario? Login(string correo, string clave)
        {
            var usuario = _repository.ObtenerPorCorreo(correo);

            if (usuario == null || string.IsNullOrEmpty(usuario.Clave))
                return null;

            bool esValida = BCrypt.Net.BCrypt.Verify(clave, usuario.Clave);
            if (!esValida)
                return null;

            usuario.Clave = string.Empty; // nunca se devuelve el hash
            return usuario;
        }

        public string? Registrar(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre) || string.IsNullOrWhiteSpace(usuario.Correo) || string.IsNullOrWhiteSpace(usuario.Clave))
                return "Todos los campos son obligatorios.";

            var existente = _repository.ObtenerPorCorreo(usuario.Correo.Trim());
            if (existente != null)
                return "Ese correo ya está registrado. Intenta iniciar sesión o usa otro correo.";

            usuario.Correo = usuario.Correo.Trim();
            usuario.Clave = BCrypt.Net.BCrypt.HashPassword(usuario.Clave);
            _repository.Registrar(usuario);

            return null; 
        }

        public List<Usuario> ObtenerTodos()
        {
            var usuarios = _repository.ObtenerTodos();
            foreach (var u in usuarios)
                u.Clave = string.Empty;

            return usuarios;
        }

        public Usuario? ObtenerPorId(int idUsuario)
        {
            var usuario = _repository.ObtenerPorId(idUsuario);
            if (usuario != null)
                usuario.Clave = string.Empty;

            return usuario;
        }

        public string? ActualizarDatos(int idUsuario, string nombre, string correo, string? telefono)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(correo))
                return "El nombre y el correo son obligatorios.";

            var existente = _repository.ObtenerPorCorreo(correo.Trim());
            if (existente != null && existente.IdUsuario != idUsuario)
                return "Ese correo ya está siendo usado por otra cuenta.";

            _repository.ActualizarDatos(idUsuario, nombre.Trim(), correo.Trim(), telefono);
            return null;
        }

        public string? CambiarPassword(int idUsuario, string claveActual, string claveNueva)
        {
            var usuario = _repository.ObtenerPorId(idUsuario);
            if (usuario == null)
                return "Usuario no encontrado.";

            if (string.IsNullOrEmpty(usuario.Clave) || !BCrypt.Net.BCrypt.Verify(claveActual, usuario.Clave))
                return "La contraseña actual no es correcta.";

            if (string.IsNullOrWhiteSpace(claveNueva) || claveNueva.Length < 6)
                return "La nueva contraseña debe tener al menos 6 caracteres.";

            var nuevoHash = BCrypt.Net.BCrypt.HashPassword(claveNueva);
            _repository.ActualizarPassword(idUsuario, nuevoHash);
            return null;
        }

        public void ActualizarFoto(int idUsuario, string fotoUrl) => _repository.ActualizarFoto(idUsuario, fotoUrl);
    }
}

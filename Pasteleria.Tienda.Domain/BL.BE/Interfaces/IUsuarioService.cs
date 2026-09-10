using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IUsuarioService
    {
        Usuario? Login(string correo, string clave);
        string? Registrar(Usuario usuario);

        void ActualizarFoto(int idUsuario, string fotoUrl);
        List<Usuario> ObtenerTodos();
        Usuario? ObtenerPorId(int idUsuario);
        string? ActualizarDatos(int idUsuario, string nombre, string correo, string? telefono);
        string? CambiarPassword(int idUsuario, string claveActual, string claveNueva);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario? ObtenerPorCorreo(string correo);
        Usuario? ObtenerPorId(int idUsuario);
        void Registrar(Usuario usuario);
        void ActualizarDatos(int idUsuario, string nombre, string correo, string? telefono);
        void ActualizarPassword(int idUsuario, string nuevoHash);
        void ActualizarFoto(int idUsuario, string fotoUrl);
        List<Usuario> ObtenerTodos();
    }
}

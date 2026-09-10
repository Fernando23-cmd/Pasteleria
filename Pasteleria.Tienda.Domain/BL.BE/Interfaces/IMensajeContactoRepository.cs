using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IMensajeContactoRepository
    {
        void Crear(MensajeContacto mensaje);
        List<MensajeContacto> ListarTodos();
        void MarcarLeido(int idMensaje);
        void Responder(int idMensaje, string respuesta);
        List<MensajeContacto> ListarPorUsuario(int idUsuario);
    }
}

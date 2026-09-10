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
    public class MensajeContactoService : IMensajeContactoService
    {
        private readonly IMensajeContactoRepository _repository;

        public MensajeContactoService(IMensajeContactoRepository repository)
        {
            _repository = repository;
        }

        public void Crear(MensajeContacto mensaje) => _repository.Crear(mensaje);
        public List<MensajeContacto> ListarTodos() => _repository.ListarTodos();
        public void MarcarLeido(int idMensaje) => _repository.MarcarLeido(idMensaje);

        public List<MensajeContacto> ListarPorUsuario(int idUsuario) => _repository.ListarPorUsuario(idUsuario);
        public void Responder(int idMensaje, string respuesta) => _repository.Responder(idMensaje, respuesta);
    }
}

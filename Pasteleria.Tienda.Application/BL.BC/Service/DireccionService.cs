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
    public class DireccionService : IDireccionService
    {
        private readonly IDireccionRepository _repository;

        public DireccionService(IDireccionRepository repository)
        {
            _repository = repository;
        }

        public List<Direccion> ListarPorUsuario(int idUsuario) => _repository.ListarPorUsuario(idUsuario);

        public Direccion? ObtenerPorId(int idDireccion) => _repository.ObtenerPorId(idDireccion);

        public int Crear(Direccion direccion) => _repository.Crear(direccion);
    }
}
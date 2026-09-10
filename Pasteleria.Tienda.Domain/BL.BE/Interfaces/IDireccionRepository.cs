using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.Domain.BL.BE.Interfaces
{
    public interface IDireccionRepository
    {
        List<Direccion> ListarPorUsuario(int idUsuario);
        Direccion? ObtenerPorId(int idDireccion);
        int Crear(Direccion direccion);
    }
}

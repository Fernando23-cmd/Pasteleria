using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Pasteleria.Tienda.DL.DALC.Persistence
{
    public interface IBDConexion
    {
        SqlConnection ObtenerConexion();
    }
}

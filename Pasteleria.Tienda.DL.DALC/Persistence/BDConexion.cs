using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace Pasteleria.Tienda.DL.DALC.Persistence
{
    public class BDConexion : IBDConexion
    {
        private readonly IConfiguration _configuration;

        public BDConexion(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection ObtenerConexion()
        {
            var connectionString = _configuration.GetConnectionString("BDConexion"); 
            return new SqlConnection(connectionString);
        }
    }
}
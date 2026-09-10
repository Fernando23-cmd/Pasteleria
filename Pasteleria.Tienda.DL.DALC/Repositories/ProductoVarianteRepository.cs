using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.DL.DALC.Persistence;

namespace Pasteleria.Tienda.DL.DALC.Repositories
{
    public class ProductoVarianteRepository : IProductoVarianteRepository
    {
        private readonly IBDConexion _conexion;

        public ProductoVarianteRepository(IBDConexion conexion)
        {
            _conexion = conexion;
        }

        private static ProductoVariante Mapear(SqlDataReader dr)
        {
            return new ProductoVariante
            {
                IdVariante = Convert.ToInt32(dr["IdVariante"]),
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                NombrePresentacion = dr["NombrePresentacion"].ToString()!,
                Precio = Convert.ToDecimal(dr["Precio"]),
                Stock = Convert.ToInt32(dr["Stock"]),
                ImagenUrl = dr["ImagenUrl"] == DBNull.Value ? null : dr["ImagenUrl"].ToString(),
                EsPredeterminada = Convert.ToBoolean(dr["EsPredeterminada"]),
                Estado = Convert.ToBoolean(dr["Estado"])
            };
        }

        public List<ProductoVariante> ListarPorProducto(int idProducto)
        {
            var lista = new List<ProductoVariante>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ListarVariantesPorProducto", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }

            return lista;
        }

        public ProductoVariante? ObtenerPorId(int idVariante)
        {
            ProductoVariante? variante = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ObtenerVariantePorId", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdVariante", idVariante);

                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    variante = Mapear(dr);
            }

            return variante;
        }

        public void Crear(ProductoVariante v)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_CrearVariante", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdProducto", v.IdProducto);
                cmd.Parameters.AddWithValue("@NombrePresentacion", v.NombrePresentacion);
                cmd.Parameters.AddWithValue("@Precio", v.Precio);
                cmd.Parameters.AddWithValue("@Stock", v.Stock);
                cmd.Parameters.AddWithValue("@ImagenUrl", (object?)v.ImagenUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EsPredeterminada", v.EsPredeterminada);

                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(ProductoVariante v)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ActualizarVariante", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdVariante", v.IdVariante);
                cmd.Parameters.AddWithValue("@NombrePresentacion", v.NombrePresentacion);
                cmd.Parameters.AddWithValue("@Precio", v.Precio);
                cmd.Parameters.AddWithValue("@Stock", v.Stock);
                cmd.Parameters.AddWithValue("@ImagenUrl", (object?)v.ImagenUrl ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void DescontarStock(int idVariante, int cantidad)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_DescontarStockVariante", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdVariante", idVariante);
                cmd.Parameters.AddWithValue("@Cantidad", cantidad);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
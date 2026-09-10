using Pasteleria.Tienda.DL.DALC.Persistence;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Pasteleria.Tienda.DL.DALC.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly IBDConexion _conexion;

        public ProductoRepository(IBDConexion conexion)
        {
            _conexion = conexion;
        }

        private static Producto Mapear(SqlDataReader dr)
        {
            return new Producto
            {
                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                Nombre = dr["Nombre"].ToString()!,
                Descripcion = dr["Descripcion"].ToString()!,
                Categoria = dr["Categoria"].ToString()!,
                Tamano = dr["Tamano"] == DBNull.Value ? null : dr["Tamano"].ToString(),
                Sabores = dr["Sabores"] == DBNull.Value ? null : dr["Sabores"].ToString(),
                Precio = Convert.ToDecimal(dr["Precio"]),
                PrecioOferta = dr["PrecioOferta"] == DBNull.Value ? null : Convert.ToDecimal(dr["PrecioOferta"]),
                Stock = Convert.ToInt32(dr["Stock"]),
                ImagenUrl = dr["ImagenUrl"].ToString()!,
                ImagenUrl2 = dr["ImagenUrl2"] == DBNull.Value ? null : dr["ImagenUrl2"].ToString(),
                ImagenUrl3 = dr["ImagenUrl3"] == DBNull.Value ? null : dr["ImagenUrl3"].ToString(),
                Rating = Convert.ToDecimal(dr["Rating"]),
                Destacado = Convert.ToBoolean(dr["Destacado"]),
                Estado = Convert.ToBoolean(dr["Estado"]),
                FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"])
            };
        }

        public List<Producto> Listar(string? categoria, bool? soloOfertas, string? busqueda, bool soloActivos)
        {
            var lista = new List<Producto>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                var cmd = new SqlCommand("sp_ListarProductos", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Categoria", (object?)categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SoloOfertas", (object?)soloOfertas ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Busqueda", (object?)busqueda ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SoloActivos", soloActivos);

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }

            return lista;
        }

        public List<Producto> ListarDestacados(int cantidad)
        {
            var lista = new List<Producto>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                var cmd = new SqlCommand("sp_ListarProductosDestacados", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Cantidad", cantidad);

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }

            return lista;
        }

        public Producto? ObtenerPorId(int idProducto)
        {
            Producto? producto = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                var cmd = new SqlCommand("sp_ObtenerProductoPorId", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);

                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    producto = Mapear(dr);
            }

            return producto;
        }

        public void Crear(Producto p)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                var cmd = new SqlCommand("sp_CrearProducto", cn) { CommandType = CommandType.StoredProcedure };
                AgregarParametros(cmd, p);

                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Producto p)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                var cmd = new SqlCommand("sp_ActualizarProducto", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
                AgregarParametros(cmd, p);

                cmd.ExecuteNonQuery();
            }
        }

        private static void AgregarParametros(SqlCommand cmd, Producto p)
        {
            cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion", p.Descripcion);
            cmd.Parameters.AddWithValue("@Categoria", p.Categoria);
            cmd.Parameters.AddWithValue("@Tamano", (object?)p.Tamano ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Sabores", (object?)p.Sabores ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Precio", p.Precio);
            cmd.Parameters.AddWithValue("@PrecioOferta", (object?)p.PrecioOferta ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Stock", p.Stock);
            cmd.Parameters.AddWithValue("@ImagenUrl", p.ImagenUrl);
            cmd.Parameters.AddWithValue("@ImagenUrl2", (object?)p.ImagenUrl2 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ImagenUrl3", (object?)p.ImagenUrl3 ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Destacado", p.Destacado);
        }

        public void CambiarEstado(int idProducto, bool estado)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                var cmd = new SqlCommand("sp_CambiarEstadoProducto", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                cmd.Parameters.AddWithValue("@Estado", estado);

                cmd.ExecuteNonQuery();
            }
        }

        public void DescontarStock(int idProducto, int cantidad)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();

                var cmd = new SqlCommand("sp_DescontarStockProducto", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                cmd.Parameters.AddWithValue("@Cantidad", cantidad);

                cmd.ExecuteNonQuery();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.DL.DALC.Persistence;

namespace Pasteleria.Tienda.DL.DALC.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly IBDConexion _conexion;

        public PedidoRepository(IBDConexion conexion)
        {
            _conexion = conexion;
        }

        public int Crear(Pedido pedido)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                using SqlTransaction tx = cn.BeginTransaction();

                try
                {
                    var cmd = new SqlCommand("sp_CrearPedido", cn, tx) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@IdUsuario", pedido.IdUsuario);
                    cmd.Parameters.AddWithValue("@IdDireccion", (object?)pedido.IdDireccion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@FechaEntrega", (object?)pedido.FechaEntrega ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MetodoPago", (object?)pedido.MetodoPago ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Total", pedido.Total);

                    int idPedido = Convert.ToInt32(cmd.ExecuteScalar());

                    foreach (var det in pedido.Detalles)
                    {
                        var cmdDet = new SqlCommand("sp_CrearPedidoDetalle", cn, tx) { CommandType = CommandType.StoredProcedure };
                        cmdDet.Parameters.AddWithValue("@IdPedido", idPedido);
                        cmdDet.Parameters.AddWithValue("@IdProducto", det.IdProducto);
                        cmdDet.Parameters.AddWithValue("@Cantidad", det.Cantidad);
                        cmdDet.Parameters.AddWithValue("@PrecioUnitario", det.PrecioUnitario);
                        cmdDet.ExecuteNonQuery();

                        var cmdStock = new SqlCommand("sp_DescontarStockProducto", cn, tx) { CommandType = CommandType.StoredProcedure };
                        cmdStock.Parameters.AddWithValue("@IdProducto", det.IdProducto);
                        cmdStock.Parameters.AddWithValue("@Cantidad", det.Cantidad);
                        cmdStock.ExecuteNonQuery();
                    }

                    tx.Commit();
                    return idPedido;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        private static Pedido MapearPedido(SqlDataReader dr)
        {
            return new Pedido
            {
                IdPedido = Convert.ToInt32(dr["IdPedido"]),
                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                IdDireccion = dr["IdDireccion"] == DBNull.Value ? null : Convert.ToInt32(dr["IdDireccion"]),
                FechaPedido = Convert.ToDateTime(dr["FechaPedido"]),
                FechaEntrega = dr["FechaEntrega"] == DBNull.Value ? null : Convert.ToDateTime(dr["FechaEntrega"]),
                Estado = dr["Estado"].ToString()!,
                MetodoPago = dr["MetodoPago"] == DBNull.Value ? null : dr["MetodoPago"].ToString(),
                Total = Convert.ToDecimal(dr["Total"]),
                MotivoCancelacion = dr["MotivoCancelacion"] == DBNull.Value ? null : dr["MotivoCancelacion"].ToString(),
            };
        }

        public List<Pedido> ListarTodos()
        {
            var lista = new List<Pedido>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ListarPedidos", cn) { CommandType = CommandType.StoredProcedure };

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(MapearPedido(dr));
            }

            return lista;
        }

        public List<Pedido> ListarPorUsuario(int idUsuario)
        {
            var lista = new List<Pedido>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ListarPedidosPorUsuario", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(MapearPedido(dr));
            }

            return lista;
        }

        public Pedido? ObtenerPorId(int idPedido)
        {
            Pedido? pedido = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ObtenerPedidoPorId", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdPedido", idPedido);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                        pedido = MapearPedido(dr);
                }
            }

            if (pedido != null)
            {
                using (SqlConnection cn = _conexion.ObtenerConexion())
                {
                    cn.Open();
                    var cmd = new SqlCommand("sp_ListarDetallePedido", cn) { CommandType = CommandType.StoredProcedure };
                    cmd.Parameters.AddWithValue("@IdPedido", idPedido);

                    using var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        pedido.Detalles.Add(new PedidoDetalle
                        {
                            IdPedidoDetalle = Convert.ToInt32(dr["IdPedidoDetalle"]),
                            IdPedido = Convert.ToInt32(dr["IdPedido"]),
                            IdProducto = Convert.ToInt32(dr["IdProducto"]),
                            NombreProducto = dr["NombreProducto"].ToString()!,
                            ImagenUrl = dr["ImagenUrl"].ToString()!,
                            PrecioUnitario = Convert.ToDecimal(dr["PrecioUnitario"]),
                            Cantidad = Convert.ToInt32(dr["Cantidad"]),
                            Subtotal = Convert.ToDecimal(dr["Subtotal"])
                        });
                    }
                }
            }

            return pedido;
        }

        public void ActualizarEstado(int idPedido, string estado, string? motivoCancelacion = null)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ActualizarEstadoPedido", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdPedido", idPedido);
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@MotivoCancelacion", (object?)motivoCancelacion ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public List<(string NombreProducto, int CantidadVendida, decimal TotalVendido)> TopProductos(int cantidad)
        {
            var lista = new List<(string, int, decimal)>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ReporteTopProductos", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Cantidad", cantidad);

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add((
                        dr["NombreProducto"].ToString()!,
                        Convert.ToInt32(dr["CantidadVendida"]),
                        Convert.ToDecimal(dr["TotalVendido"])
                    ));
                }
            }

            return lista;
        }
    }
}
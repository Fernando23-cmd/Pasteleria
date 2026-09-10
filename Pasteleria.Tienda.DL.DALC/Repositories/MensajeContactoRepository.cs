using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.DL.DALC.Persistence;

namespace Pasteleria.Tienda.DL.DALC.Repositories
{
    public class MensajeContactoRepository : IMensajeContactoRepository
    {
        private readonly IBDConexion _conexion;

        public MensajeContactoRepository(IBDConexion conexion)
        {
            _conexion = conexion;
        }

        private static MensajeContacto Mapear(SqlDataReader dr)
        {
            return new MensajeContacto
            {
                IdMensaje = Convert.ToInt32(dr["IdMensaje"]),
                Nombre = dr["Nombre"].ToString()!,
                Correo = dr["Correo"].ToString()!,
                Asunto = dr["Asunto"] == DBNull.Value ? null : dr["Asunto"].ToString(),
                Mensaje = dr["Mensaje"].ToString()!,
                FechaEnvio = Convert.ToDateTime(dr["FechaEnvio"]),
                Leido = Convert.ToBoolean(dr["Leido"]),
                IdUsuario = dr["IdUsuario"] == DBNull.Value ? null : Convert.ToInt32(dr["IdUsuario"]),
                Respuesta = dr["Respuesta"] == DBNull.Value ? null : dr["Respuesta"].ToString(),
                FechaRespuesta = dr["FechaRespuesta"] == DBNull.Value ? null : Convert.ToDateTime(dr["FechaRespuesta"])
            };
        }

        public void Crear(MensajeContacto m)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_CrearMensajeContacto", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Nombre", m.Nombre);
                cmd.Parameters.AddWithValue("@Correo", m.Correo);
                cmd.Parameters.AddWithValue("@Asunto", (object?)m.Asunto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Mensaje", m.Mensaje);
                cmd.Parameters.AddWithValue("@IdUsuario", (object?)m.IdUsuario ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public List<MensajeContacto> ListarTodos()
        {
            var lista = new List<MensajeContacto>();
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ListarMensajesContacto", cn) { CommandType = CommandType.StoredProcedure };
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) lista.Add(Mapear(dr));
            }
            return lista;
        }

        public List<MensajeContacto> ListarPorUsuario(int idUsuario)
        {
            var lista = new List<MensajeContacto>();
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ListarMensajesPorUsuario", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                using var dr = cmd.ExecuteReader();
                while (dr.Read()) lista.Add(Mapear(dr));
            }
            return lista;
        }

        public void MarcarLeido(int idMensaje)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_MarcarMensajeLeido", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdMensaje", idMensaje);
                cmd.ExecuteNonQuery();
            }
        }

        public void Responder(int idMensaje, string respuesta)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ResponderMensaje", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdMensaje", idMensaje);
                cmd.Parameters.AddWithValue("@Respuesta", respuesta);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
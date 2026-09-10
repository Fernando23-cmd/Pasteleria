using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.DL.DALC.Persistence;

namespace Pasteleria.Tienda.DL.DALC.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IBDConexion _conexion;

        public UsuarioRepository(IBDConexion conexion)
        {
            _conexion = conexion;
        }

        private static Usuario Mapear(SqlDataReader dr)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                Nombre = dr["Nombre"].ToString()!,
                Correo = dr["Correo"].ToString()!,
                Clave = dr["Clave"].ToString()!,
                Telefono = dr["Telefono"] == DBNull.Value ? null : dr["Telefono"].ToString(),
                Rol = dr["Rol"].ToString()!,
                Estado = Convert.ToBoolean(dr["Estado"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"]),
                FotoUrl = dr["FotoUrl"] == DBNull.Value ? null : dr["FotoUrl"].ToString(),
            };
        }

        public Usuario? ObtenerPorCorreo(string correo)
        {
            Usuario? usuario = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ObtenerUsuarioPorCorreo", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Correo", correo);

                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    usuario = Mapear(dr);
            }

            return usuario;
        }

        public Usuario? ObtenerPorId(int idUsuario)
        {
            Usuario? usuario = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ObtenerUsuarioPorId", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    usuario = Mapear(dr);
            }

            return usuario;
        }

        public void Registrar(Usuario usuario)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_RegistrarUsuario", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@Correo", usuario.Correo);
                cmd.Parameters.AddWithValue("@Clave", usuario.Clave);
                cmd.Parameters.AddWithValue("@Telefono", (object?)usuario.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Rol", usuario.Rol);

                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarDatos(int idUsuario, string nombre, string correo, string? telefono)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ActualizarDatosUsuario", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@Telefono", (object?)telefono ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarPassword(int idUsuario, string nuevoHash)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ActualizarPasswordUsuario", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@Clave", nuevoHash);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ListarUsuarios", cn) { CommandType = CommandType.StoredProcedure };

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }

            return lista;
        }

        public void ActualizarFoto(int idUsuario, string fotoUrl)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ActualizarFotoUsuario", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                cmd.Parameters.AddWithValue("@FotoUrl", fotoUrl);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Pasteleria.Tienda.Domain.BL.BE.Entities;
using Pasteleria.Tienda.Domain.BL.BE.Interfaces;
using Pasteleria.Tienda.DL.DALC.Persistence;

namespace Pasteleria.Tienda.DL.DALC.Repositories
{
    public class DireccionRepository : IDireccionRepository
    {
        private readonly IBDConexion _conexion;

        public DireccionRepository(IBDConexion conexion)
        {
            _conexion = conexion;
        }

        private static Direccion Mapear(SqlDataReader dr)
        {
            return new Direccion
            {
                IdDireccion = Convert.ToInt32(dr["IdDireccion"]),
                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                Calle = dr["Calle"].ToString()!,
                Distrito = dr["Distrito"].ToString()!,
                Referencia = dr["Referencia"] == DBNull.Value ? null : dr["Referencia"].ToString(),
                Predeterminada = Convert.ToBoolean(dr["Predeterminada"]),
                Departamento = dr["Departamento"] == DBNull.Value ? null : dr["Departamento"].ToString(),
                Provincia = dr["Provincia"] == DBNull.Value ? null : dr["Provincia"].ToString(),
                Etiqueta = dr["Etiqueta"] == DBNull.Value ? "Casa" : dr["Etiqueta"].ToString()!,
                NombreContacto = dr["NombreContacto"] == DBNull.Value ? null : dr["NombreContacto"].ToString(),
                Telefono = dr["Telefono"] == DBNull.Value ? null : dr["Telefono"].ToString(),
                Latitud = dr["Latitud"] == DBNull.Value ? null : Convert.ToDecimal(dr["Latitud"]),
                Longitud = dr["Longitud"] == DBNull.Value ? null : Convert.ToDecimal(dr["Longitud"])
            };
        }

        public List<Direccion> ListarPorUsuario(int idUsuario)
        {
            var lista = new List<Direccion>();

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ListarDireccionesPorUsuario", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                using var dr = cmd.ExecuteReader();
                while (dr.Read())
                    lista.Add(Mapear(dr));
            }

            return lista;
        }

        public Direccion? ObtenerPorId(int idDireccion)
        {
            Direccion? direccion = null;

            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_ObtenerDireccionPorId", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdDireccion", idDireccion);

                using var dr = cmd.ExecuteReader();
                if (dr.Read())
                    direccion = Mapear(dr);
            }

            return direccion;
        }

        public int Crear(Direccion d)
        {
            using (SqlConnection cn = _conexion.ObtenerConexion())
            {
                cn.Open();
                var cmd = new SqlCommand("sp_CrearDireccion", cn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@IdUsuario", d.IdUsuario);
                cmd.Parameters.AddWithValue("@Calle", d.Calle);
                cmd.Parameters.AddWithValue("@Distrito", d.Distrito);
                cmd.Parameters.AddWithValue("@Referencia", (object?)d.Referencia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Predeterminada", d.Predeterminada);
                cmd.Parameters.AddWithValue("@Departamento", (object?)d.Departamento ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Provincia", (object?)d.Provincia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Etiqueta", d.Etiqueta);
                cmd.Parameters.AddWithValue("@NombreContacto", (object?)d.NombreContacto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Telefono", (object?)d.Telefono ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Latitud", (object?)d.Latitud ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Longitud", (object?)d.Longitud ?? DBNull.Value);

                var idGenerado = cmd.ExecuteScalar();
                return Convert.ToInt32(idGenerado);
            }
        }
    }
}
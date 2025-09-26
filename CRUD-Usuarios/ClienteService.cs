using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace CRUD_Usuarios
{
    internal class ClienteService
    {
        private readonly Conexiondb conexiondb = new Conexiondb();

        // INSERTAR cliente
        public void InsertarCliente(Cliente cliente)
        {
            using (SqlConnection conn = conexiondb.AbrirConexion())
            {
                if (conn == null) return;

                using (SqlCommand cmd = new SqlCommand("sp_InsertarCliente", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idCliente", cliente.IdCliente);
                    cmd.Parameters.AddWithValue("@NombreCompañia", cliente.NombreCompañia);
                    cmd.Parameters.AddWithValue("@NombreContacto", (object)cliente.NombreContacto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CargoContacto", (object)cliente.CargoContacto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Direccion", (object)cliente.Direccion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Ciudad", (object)cliente.Ciudad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Region", (object)cliente.Region ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CodPostal", (object)cliente.CodPostal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Pais", (object)cliente.Pais ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Fax", (object)cliente.Fax ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // LISTAR clientes
        public List<Cliente> ListarClientes()
        {
            var lista = new List<Cliente>();

            using (SqlConnection conn = conexiondb.AbrirConexion())
            {
                if (conn == null) return lista;

                using (SqlCommand cmd = new SqlCommand("sp_ListarClientes", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Cliente
                            {
                                IdCliente = reader["idCliente"].ToString(),
                                NombreCompañia = reader["NombreCompañia"].ToString(),
                                NombreContacto = reader["NombreContacto"]?.ToString(),
                                CargoContacto = reader["CargoContacto"]?.ToString(),
                                Direccion = reader["Direccion"]?.ToString(),
                                Ciudad = reader["Ciudad"]?.ToString(),
                                Region = reader["Region"]?.ToString(),
                                CodPostal = reader["CodPostal"]?.ToString(),
                                Pais = reader["Pais"]?.ToString(),
                                Telefono = reader["Telefono"]?.ToString(),
                                Fax = reader["Fax"]?.ToString(),
                                Activo = Convert.ToBoolean(reader["Activo"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

        // OBTENER cliente por ID
        public Cliente ObtenerClientePorContacto(string nombreContacto)
        {
            Cliente cliente = null;

            using (SqlConnection conn = conexiondb.AbrirConexion())
            {
                if (conn == null) return null;

                using (SqlCommand cmd = new SqlCommand("sp_ObtenerClientePorContacto", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreContacto", nombreContacto);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            cliente = new Cliente
                            {
                                IdCliente = reader["idCliente"].ToString(),
                                NombreCompañia = reader["NombreCompañia"].ToString(),
                                NombreContacto = reader["NombreContacto"]?.ToString(),
                                CargoContacto = reader["CargoContacto"]?.ToString(),
                                Direccion = reader["Direccion"]?.ToString(),
                                Ciudad = reader["Ciudad"]?.ToString(),
                                Region = reader["Region"]?.ToString(),
                                CodPostal = reader["CodPostal"]?.ToString(),
                                Pais = reader["Pais"]?.ToString(),
                                Telefono = reader["Telefono"]?.ToString(),
                                Fax = reader["Fax"]?.ToString(),
                                Activo = Convert.ToBoolean(reader["Activo"])
                            };
                        }
                    }
                }
            }

            return cliente;
        }


        // ACTUALIZAR cliente
        public void ActualizarCliente(Cliente cliente)
        {
            using (SqlConnection conn = conexiondb.AbrirConexion())
            {
                if (conn == null) return;

                using (SqlCommand cmd = new SqlCommand("sp_ActualizarCliente", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idCliente", cliente.IdCliente);
                    cmd.Parameters.AddWithValue("@NombreCompañia", cliente.NombreCompañia);
                    cmd.Parameters.AddWithValue("@NombreContacto", (object)cliente.NombreContacto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CargoContacto", (object)cliente.CargoContacto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Direccion", (object)cliente.Direccion ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Ciudad", (object)cliente.Ciudad ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Region", (object)cliente.Region ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CodPostal", (object)cliente.CodPostal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Pais", (object)cliente.Pais ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Telefono", (object)cliente.Telefono ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Fax", (object)cliente.Fax ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ELIMINAR cliente (lógica)
        public void EliminarCliente(string idCliente)
        {
            using (SqlConnection conn = conexiondb.AbrirConexion())
            {
                if (conn == null) return;

                using (SqlCommand cmd = new SqlCommand("sp_EliminarCliente", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idCliente", idCliente);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

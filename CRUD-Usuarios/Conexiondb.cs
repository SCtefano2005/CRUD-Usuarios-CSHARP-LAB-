using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace CRUD_Usuarios
{
    internal class Conexiondb
    {
        private SqlConnection conexion;

        // 🔹 Ajusta los valores según tu configuración
        private string cadenaConexion = "Server=localhost;Database=Neptuno;User Id=hugo;Password=mankaUqiti;TrustServerCertificate=True;";

        public SqlConnection AbrirConexion()
        {
            try
            {
                conexion = new SqlConnection(cadenaConexion);
                conexion.Open();
                Console.WriteLine("Conexión establecida con SQL Server");
                return conexion;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error SQL: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error general: " + ex.Message);
                return null;
            }
        }

        public void CerrarConexion()
        {
            if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
                Console.WriteLine("Conexión cerrada");
            }
        }
    }
}

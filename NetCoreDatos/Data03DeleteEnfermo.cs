using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;

namespace NetCoreDatos
{
    public class Data03DeleteEnfermo
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;

        public Data03DeleteEnfermo()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public async Task EliminarEnfermoAsync(int id)
        {
            string sql = "DELETE FROM ENFERMO WHERE INSCRIPCION = @id";
            this.com.Parameters.AddWithValue("@id", id);
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            int filasAfectadas = await this.com.ExecuteNonQueryAsync();
            Console.WriteLine($"Filas afectadas: {filasAfectadas}");
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task ReadEnfermosAsync()
        {
            string sql = "SELECT * FROM ENFERMO";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            SqlDataReader reader = await this.com.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                string inscripcion = reader["INSCRIPCION"].ToString();
                string apellido = reader["APELLIDO"].ToString();
                Console.WriteLine($"Inscripción: {inscripcion}, Apellido: {apellido}");
            }
            await reader.CloseAsync();
            await this.cn.CloseAsync();
        }

    }
}
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos
{
    public class Data04Salas
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public Data04Salas()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public async Task MostrarNombresSalasasync()
        {
            string sql = "SELECT NOMBRE FROM SALA";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                string nombreSala = this.reader["NOMBRE"].ToString();
                Console.WriteLine($"Nombre de la sala: {nombreSala}");
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
        }

        public async Task ModificarNombreSala(string nombreSala, string nuevoNombre)
        {
            string sql = $"UPDATE SALA SET NOMBRE = @nuevoNombre WHERE NOMBRE = @nombreSala";
            this.com.Parameters.AddWithValue("@nombreSala", nombreSala);
            this.com.Parameters.AddWithValue("@nuevoNombre", nuevoNombre);
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

        }
    }
}

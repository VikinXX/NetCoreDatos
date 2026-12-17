using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos.Repositories
{
    public class RepositorySalas
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositorySalas()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public async Task<List<string>> MostrarNombresSalasAsync()
        {
            List<string> nombres = new List<string>();
            string sql = "SELECT NOMBRE FROM SALA";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                string nombreSala = this.reader["NOMBRE"].ToString();
                nombres.Add(nombreSala);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return nombres;
        }

        public async Task<int> ModificarNombreSala(string nombreSala, string nuevoNombre)
        {
            string sql = $"UPDATE SALA SET NOMBRE = @nuevoNombre WHERE NOMBRE = @nombreSala";
            this.com.Parameters.AddWithValue("@nombreSala", nombreSala);
            this.com.Parameters.AddWithValue("@nuevoNombre", nuevoNombre);
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            int afectadas = await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

            return afectadas;
        }
    }
}

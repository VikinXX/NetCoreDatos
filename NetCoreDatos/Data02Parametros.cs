using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos
{
    public class Data02Parametros
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public Data02Parametros()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
        }

        public async Task BuscarEmpleadosDepartamentoAsync(int dato)
        {
            string sql = "SELECT * FROM EMP WHERE DEPT_NO = @dato";
            // Esta linea solo en el caso de que el dato sea un tipo de dato simple
            this.com.Parameters.AddWithValue("@dato", dato);
            // Si es un parametro complejo, se hace de la siguiente manera
            // EN LA PROXIMA SEÑORES
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string oficio = this.reader["OFICIO"].ToString();
                Console.WriteLine($"Apellido: {apellido}, Oficio: {oficio}");
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}

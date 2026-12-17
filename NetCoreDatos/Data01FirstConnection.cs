using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreDatos
{
    public class Data01FirstConnection
    {
        string connectionString;
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public Data01FirstConnection()
        {
            this.connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Password=Admin123;Trust Server Certificate=True";
            this.cn = new SqlConnection(this.connectionString);
            this.com = new SqlCommand();
            // Recuperamos el Estado de la conexión
            this.cn.StateChange += Cn_StateChange;
        }

        private void Cn_StateChange(object sender, System.Data.StateChangeEventArgs e)
        {
            Console.WriteLine($"Estado anterior: {e.OriginalState}");
            Console.WriteLine($"Estado actual: {e.CurrentState}");
        }

        public void Conectar()
        {
            if (this.cn.State == System.Data.ConnectionState.Open)
            {
                Console.WriteLine("La conexión ya está abierta");
            }
            else
            {
                this.cn.Open();
                Console.WriteLine("Conexión abierta");
            }
        }

        public void Desconectar()
        {
            this.cn.Close();
            Console.WriteLine("Conexión cerrada");
        }
        public void LeerDatos()
        {
            string sql = "SELECT * FROM EMP";
            this.com.Connection = this.cn;
            this.com.CommandType = System.Data.CommandType.Text;
            this.com.CommandText = sql;
            this.reader = this.com.ExecuteReader();
            // Para leer las columnas se leen con for
            for(int i = 0; i < this.reader.FieldCount; i++)
            {
                string columna = this.reader.GetName(i);
                Console.WriteLine(columna);
            }
            // Recuperamos la primera fila de datos
            while (this.reader.Read())
            {
                Console.WriteLine(this.reader[0] + " " + this.reader[1]);
                Console.WriteLine(this.reader["APELLIDO"]);
            }
            this.reader.Close();
        }
    }
}

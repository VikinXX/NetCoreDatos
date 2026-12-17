using NetCoreDatos;

Console.WriteLine("Hello, World!");
Data01FirstConnection data = new Data01FirstConnection();
data.Conectar();
data.Desconectar();
Console.WriteLine("Fin del programa");
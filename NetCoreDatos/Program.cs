using NetCoreDatos;
using NetCoreDatos.Repositories;

Console.WriteLine("Hello, World!");
//Data02Parametros data = new Data02Parametros();
//Console.WriteLine("Introduce el número de departamento a buscar:");
//string dato = Console.ReadLine();
//await data.BuscarEmpleadosDepartamentoAsync(int.Parse(dato));

//Data03DeleteEnfermo data = new Data03DeleteEnfermo();
//await data.ReadEnfermosAsync();
//Console.WriteLine("Introduce el número de inscripción del enfermo a eliminar:");
//int id = int.Parse(Console.ReadLine());
//await data.EliminarEnfermoAsync(id);

RepositorySalas data = new RepositorySalas();
List<string> nombres = await data.MostrarNombresSalasAsync();
foreach (string nombre in nombres)
{
    Console.WriteLine($"Nombre de la sala: {nombre}");
}
Console.WriteLine("Introduce el nombre de sala que quieres cambiar: ");
string nombreSala = Console.ReadLine();
Console.WriteLine("Introduce el nuevo nombre de la sala: ");
string nuevoNombre = Console.ReadLine();
int afectadas = await data.ModificarNombreSala(nombreSala, nuevoNombre);
Console.WriteLine($"Número de salas afectadas: {afectadas}");

Console.WriteLine("Fin del programa");
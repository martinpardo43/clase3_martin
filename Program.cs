// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

// Aprendiendo estructura de datos 
using System.Collections;
using System.Diagnostics;

string[] dias_semana = { "lunes", "martes", "miercoles", "jueves", "viernes", "sabado", "domingo" };
Console.WriteLine(dias_semana);

//Recorrer toda la lista 
for (int i = 0; i < dias_semana.Length; i++)
{
    Console.WriteLine($"El dia es: {i} - {dias_semana[i]} ");
}

//Recorriendo con foreach
foreach (var x in dias_semana)
{
    Console.WriteLine($"Desde foreach: {x} ");
}

//Imprimiendo solo un dato
Console.WriteLine($"Solo un dato: {dias_semana[3]} ");

//Un array vacio
int[] vacio = { };

//Usando metodos de arrays
decimal[] precios = { 4.5m, 3.3m, 2.0m, 4.6m };

//Ordenar de forma ascendente
Array.Sort(precios);
Console.Write($"Ordenando: {string.Join(" - ", precios)} ");

//Revertir el array
Array.Reverse(precios);
Console.Write($"Revertido: {string.Join(" - ", precios)} ");

//Listas en c# 
List<decimal> notas = new List<decimal>();
foreach (var item in notas)
{
    Console.Write($"Mis notas: {item} ");
}

//Agregando notas
notas.Add(6.8m);
notas.Add(7.0m);
notas.Add(6.5m);
Console.Write($"\n Mis notas: {string.Join(" - ", notas)} \n");

//Promedio de notas
decimal promedio = notas.Average();
Console.WriteLine($"El promdio de notas es: {promedio:F2} ");

//Aprendiendo diccionarios
Dictionary<string, int> estudiantes = new Dictionary<string, int>();

//Agregando datos 
estudiantes["Martin"] = 17;
estudiantes["Maribel"] = 17;
estudiantes["Bleimar"] = 18;

//Recorrer todo el diccionario
foreach (var item in estudiantes)
{
    Console.WriteLine($"Estudiante: {item.Key} - {item.Value} ");
}

//Buscar en base a la clave
if (estudiantes.ContainsKey("Juan"))
{
    Console.WriteLine("Si existe");
}
else
{
    Console.WriteLine("No existe");
}

//Eliminar un dato
estudiantes.Remove("Bleimar");
foreach (var item in estudiantes)
{
    Console.WriteLine($"Estudiante: {item.Key} - {item.Value} ");
}

//Actualizar datos 
estudiantes["Martin"] = 21;
foreach (var item in estudiantes)
{
    Console.WriteLine($"Estudiante: {item.Key} - {item.Value} ");
}

//Creando un CRUD basico
List<Dictionary<string, object>> productos = new List<Dictionary<string, object>>();
while (true)
{
    Console.WriteLine("Programa para productos");
    Console.WriteLine("1. Agregar producto");
    Console.WriteLine("2. Obtener todos los productos");
    Console.WriteLine("3. Actualizar un dato");
    Console.WriteLine("4. Eliminar un dato");
    Console.WriteLine("5. Salir");
    string opcion = Console.ReadLine()!;
    if (opcion == "1")
    {
        Console.WriteLine("Bienvenido a agregar producto");
        Console.WriteLine("Agregar producto");
        string nombre = Console.ReadLine()!;
        Console.WriteLine("Agregar precio");
        decimal precio = decimal.Parse(Console.ReadLine()!);
        Console.WriteLine("Agregar cantidad");
        int cantidad = int.Parse(Console.ReadLine()!);
        var producto = new Dictionary<string, object>();
        producto["nombre"] = nombre;
        producto["precio"] = precio;
        producto["cantidad"] = cantidad;
        productos.Add(producto);
        Console.WriteLine("Producto agregado ");
    }
    else if (opcion == "2")
    {
        Console.WriteLine("Bienvenido a obtener todos los productos");
        foreach (var item in productos)
        {
            Console.WriteLine($"Nombre: {item["nombre"]} - {item["precio"]} - {item["cantidad"]}");
        }
    }
    else if (opcion == "3")
    {
        Console.WriteLine("Bienvenido a actualizar un dato");
    }
    else if (opcion == "4")
    {
        Console.WriteLine("Bienvenido a eliminar un dato");
    }
    else if (opcion == "5")
    {
        Console.WriteLine("Saliendo del programa");
        break;
    }
    else
    {
        Console.WriteLine("Opcion no valida, intenta de nuevo");
    }
}
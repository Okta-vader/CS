using System;

namespace RegistroEstudiante
{
    public class Estudiante
    {
        public string Id { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string[] Telefonos { get; } = new string[3];

        public void MostrarResumen()
        {
            Console.WriteLine("\n--- Registro de Estudiante ---");
            Console.WriteLine($"ID:        {Id}");
            Console.WriteLine($"Nombre:    {Nombres} {Apellidos}");
            Console.WriteLine($"Dirección: {Direccion}");
            for (int i = 0; i < Telefonos.Length; i++)
            {
                Console.WriteLine($"Teléfono {i + 1}: {Telefonos[i]}");
            }
        }
    }

    internal class Program
    {
        static void Main()
        {
            var est = new Estudiante();

            Console.Write("ID: ");
            est.Id = Console.ReadLine() ?? string.Empty;

            Console.Write("Nombres: ");
            est.Nombres = Console.ReadLine() ?? string.Empty;

            Console.Write("Apellidos: ");
            est.Apellidos = Console.ReadLine() ?? string.Empty;

            Console.Write("Dirección: ");
            est.Direccion = Console.ReadLine() ?? string.Empty;

            for (int i = 0; i < est.Telefonos.Length; i++)
            {
                Console.Write($"Teléfono {i + 1}: ");
                est.Telefonos[i] = Console.ReadLine() ?? string.Empty;
            }

            est.MostrarResumen();
        }
    }
}
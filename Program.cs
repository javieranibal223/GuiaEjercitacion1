using System;

namespace Guia_Ejercitacion1_Javier_Anibal_Rios
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Prueba de ejercicio D ---\n");
            ICalculable figura = new Circulo(5);
            Console.WriteLine(figura.Descripcion() + " Area: " + figura.Calcular());

            Console.WriteLine("\nPrueba de ejercicio E\n");
            Console.WriteLine("\n--- Veterinaria ---");

            Veterinaria vet = new Veterinaria();

            vet.AgregarAnimal(new Perro("Scooby"));
            vet.AgregarAnimal(new Gato("Garfield"));

            vet.MostrarPacientes();

            Console.WriteLine("\nVacunando...");
            vet.VacunarTodos("Antirrábica");

            Console.ReadKey();
        }
    }
}


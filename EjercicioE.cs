using System;
using System.Collections.Generic;

namespace Guia_Ejercitacion1_Javier_Anibal_Rios
{
    public abstract class Animal
    {
        public string Nombre { get; }
        public string Especie { get; }

        public Animal(string nombre, string especie)
        {
            Nombre = nombre;
            Especie = especie;
        }

        public abstract void Hablar();

        public virtual string Descripcion()
        {
            return Nombre + " es un " + Especie;
        }
    }

    public interface IVacunable
    {
        bool EstaVacunado { get; }
        void Vacunar(string vacuna);
    }

    public interface IEntrenable
    {
        int NivelEntrenamiento { get; }
        void Entrenar(string ejercicio);
    }
    
    public class Perro : Animal, IVacunable, IEntrenable
    {
        public bool EstaVacunado { get; private set; }
        public int NivelEntrenamiento { get; private set; }

        public Perro(string nombre) : base(nombre, "Perro") { }

        public override void Hablar()
        {
            Console.WriteLine("Guau!");
        }

        public override string Descripcion()
        {
            return base.Descripcion() + " (Perro)";
        }

        public void Vacunar(string vacuna)
        {
            EstaVacunado = true;
            Console.WriteLine(Nombre + " fue vacunado con " + vacuna);
        }

        public void Entrenar(string ejercicio)
        {
            NivelEntrenamiento++;
            Console.WriteLine(Nombre + " entrenó: " + ejercicio);
        }
    }

    public class Gato : Animal, IVacunable
    {
        public bool EstaVacunado { get; private set; }

        public Gato(string nombre) : base(nombre, "Gato") { }

        public override void Hablar()
        {
            Console.WriteLine("Miau!");
        }

        public void Vacunar(string vacuna)
        {
            EstaVacunado = true;
            Console.WriteLine(Nombre + " fue vacunado con " + vacuna);
        }
    }
    
    public class Veterinaria
    {
        private List<Animal> animales = new List<Animal>();

        public void AgregarAnimal(Animal a)
        {
            animales.Add(a);
        }

        public void MostrarPacientes()
        {
            foreach (var a in animales)
            {
                Console.WriteLine(a.Descripcion());
                a.Hablar();
            }
        }

        public void VacunarTodos(string vacuna)
        {
            foreach (var a in animales)
            {
                if (a is IVacunable v)
                {
                    v.Vacunar(vacuna);
                }
            }
        }
    }
}
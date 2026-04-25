using System;

namespace Guia_Ejercitacion1_Javier_Anibal_Rios
{
    // D1
    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Persona(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }

        public virtual void Saludar()
        {
            Console.WriteLine("Hola, soy " + Nombre + ", tengo " + Edad + " años.");
        }
    }

    public class Estudiante : Persona
    {
        public string Carrera { get; set; }

        public Estudiante(string nombre, int edad, string carrera)
            : base(nombre, edad)
        {
            Carrera = carrera;
        }

        public override void Saludar()
        {
            Console.WriteLine("Soy " + Nombre + ", estudiante de " + Carrera + ".");
        }
    }

    // D2
    public interface ICalculable
    {
        double Calcular();
        string Descripcion();
    }

    public class Circulo : ICalculable
    {
        public double Radio { get; private set; }

        public Circulo(double radio)
        {
            Radio = radio;
        }

        public double Calcular()
        {
            return 3.14 * Radio * Radio;
        }

        public string Descripcion()
        {
            return "Circulo de radio " + Radio;
        }
    }
}